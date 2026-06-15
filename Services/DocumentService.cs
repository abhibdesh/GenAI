using GenAI.Interfaces;
using GenAI.Models;
using MongoDB.Driver;

namespace GenAI.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IMongoCollection<Document> _documents;
        private IMongoCollection<DocumentChunk> _chunks;
        private readonly IPdfTextExtractor _pdfTextExtractor;
        private readonly ITextChunkingService _textChunkingService;
        private readonly IEmbeddingService _embeddingService;
        public DocumentService(
    IMongoDbService mongoDbService,
    IPdfTextExtractor pdfTextExtractor,
    ITextChunkingService textChunkingService,
    IEmbeddingService embeddingService
    )
        {
            _documents = mongoDbService
                .Database
                .GetCollection<Document>("documents");

            _chunks = mongoDbService
                .Database
                .GetCollection<DocumentChunk>("document_chunks");

            _pdfTextExtractor = pdfTextExtractor;
            _textChunkingService = textChunkingService;
            _embeddingService = embeddingService;


        }

        public async Task UploadAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var filePath = Path.Combine(uploadsFolder, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            var extractedText = _pdfTextExtractor.ExtractText(filePath);

            var document = new Document
            {
                FileName = file.FileName,
                FilePath = filePath,
                UploadedAt = DateTime.UtcNow,
                ExtractedText = extractedText,
                
                
            };

            await _documents.InsertOneAsync(document);

            var chunks = _textChunkingService.Chunk(extractedText);


            var chunkDocuments = new List<DocumentChunk>();


            foreach (var (chunk, index) in chunks.Select((c, i) => (c, i)))
            {
                var embedding = await _embeddingService.GenerateEmbeddingAsync(chunk);

                chunkDocuments.Add(new DocumentChunk
                {
                    DocumentId = document.Id,
                    Content = chunk,
                    ChunkIndex = index,
                    Embedding = embedding
                });
            }

            await _chunks.InsertManyAsync(chunkDocuments);


        }
    }
}

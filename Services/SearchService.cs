using GenAI.Interfaces;
using GenAI.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GenAI.Services
{
    public class RetrievalService : ISearchService
    {
        private readonly IMongoCollection<DocumentChunk> _chunks;
        private readonly IEmbeddingService _embeddingService;

        public RetrievalService(
            IMongoDbService mongoDbService,
            IEmbeddingService embeddingService)
        {
            _chunks = mongoDbService
                .Database
                .GetCollection<DocumentChunk>("document_chunks");

            _embeddingService = embeddingService;
        }

        public async Task<List<DocumentChunk>> SearchAsync(string query)
        {
            var queryEmbedding =
                await _embeddingService.GenerateEmbeddingAsync(query);

            var pipeline = new[]
            {
                new BsonDocument
                {
                    {
                        "$vectorSearch",
                        new BsonDocument
                        {
                            { "index", "vector_index" },
                            { "path", "Embedding" },
                            { "queryVector", new BsonArray(queryEmbedding) },
                            { "numCandidates", 100 },
                            { "limit", 5 }
                        }
                    }
                }
            };

            var results = await _chunks
                .Aggregate<DocumentChunk>(pipeline)
                .ToListAsync();

            return results;
        }

   
        public async Task<List<string>> SearchAsyncChat(List<float> query)
        {
            var pipeline = new[]
                        {
                new BsonDocument
                {
                    {
                        "$vectorSearch",
                        new BsonDocument
                        {
                            { "index", "vector_index" },
                            { "path", "Embedding" },
                            { "queryVector", new BsonArray(query) },
                            { "numCandidates", 100 },
                            { "limit", 5 }
                        }
                    }
                }
            };

            var results = await _chunks
                .Aggregate<DocumentChunk>(pipeline)
                .ToListAsync();

            return results
                   .Select(x => x.Content)
                   .ToList();
        }
    }
}
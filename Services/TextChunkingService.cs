using GenAI.Interfaces;

namespace GenAI.Services
{
    public class TextChunkingService : ITextChunkingService
    {
        public List<string> Chunk(string text, int chunkSize = 500, int overlap = 50)
        {
            var chunks = new List<string>();
            if (overlap > chunkSize)
            {
                throw new ArgumentException("Overlap cannot be greater than chunk size.");
            }

            for (int i = 0; i < text.Length; i += (chunkSize-overlap))
            {
                var length = Math.Min(chunkSize, text.Length - i);

                chunks.Add(text.Substring(i, length));
                
                if (i + length >= text.Length)
                    break;
            }

            return chunks;
        }
    }
}

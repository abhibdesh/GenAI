namespace GenAI.Interfaces
{
    public interface ITextChunkingService
    {
        List<string> Chunk(string text, int chunkSize = 500, int overlap=50);

    }
}

namespace GenAI.Interfaces
{
    public interface ISearchService
    {
        Task<List<DocumentChunk>> SearchAsync(string query);
        Task<List<string>> SearchAsyncChat(List<float> query);

    }
}

namespace GenAI.Interfaces
{
    public interface IDocumentService
    {
        Task UploadAsync(IFormFile file);
    }
}

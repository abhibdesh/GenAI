using GenAI.Models;

namespace GenAI.Interfaces
{
    public interface IChatService
    {
        Task<string> GetChatResponseAsync(ChatRequest request);
    }
}

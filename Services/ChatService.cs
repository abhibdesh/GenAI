using System.Text;
using GenAI.Configurations;
using GenAI.Interfaces;
using GenAI.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace GenAI.Services
{
    public class ChatService : IChatService
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly ISearchService _searchService;
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _chatApiUrl;

        public ChatService(
      IOptions<GeminiSettings> settings,
      HttpClient httpClient,
      IEmbeddingService embeddingService,
      ISearchService searchService)
        {
            _apiKey = settings.Value.ApiKey;
            _chatApiUrl = settings.Value.ChatURL;
            _httpClient = httpClient;

            _embeddingService = embeddingService;
            _searchService = searchService;
        }
        public async Task<string> GetChatResponseAsync(ChatRequest request)
        {
            try {
                // 1. Generate query embedding
                var queryEmbedding =
                    await _embeddingService.GenerateEmbeddingAsync(request.Message);

                // 2. Search relevant chunks
                var relevantChunks =
                    await _searchService.SearchAsyncChat(queryEmbedding);

                // 3. Build context
                var context = string.Join("\n", relevantChunks);

                // 4. Create prompt
                var prompt = $@"
You are a resume screening assistant.

Using ONLY the resume context below, evaluate whether the candidate matches the job description.

Return:
1. Match Percentage
2. Matching Skills
3. Missing Skills
4. Summary

Resume Context:
{context}

Job Description:
{request.Message}
";

                // 5. Gemini request body
                var body = new
                {
                    contents = new[]
                    {
                new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = prompt
                        }
                    }
                }
            }
                };

                var json = JsonConvert.SerializeObject(body);

                // 6. Call Gemini
                var response = await _httpClient.PostAsync(
                    $"{_chatApiUrl}={_apiKey}",
                    new StringContent(json, Encoding.UTF8, "application/json"));

                var responseContent =
                    await response.Content.ReadAsStringAsync();

                response.EnsureSuccessStatusCode();

                dynamic result =
                    JsonConvert.DeserializeObject(responseContent)!;

                return result.candidates[0]
                    .content.parts[0]
                    .text.ToString();
            }
            catch(Exception) {
                throw;
            }
        }
    }
}

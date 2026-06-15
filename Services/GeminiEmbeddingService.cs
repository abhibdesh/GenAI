using GenAI.Configurations;
using GenAI.Interfaces;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

public class GeminiEmbeddingService : IEmbeddingService
{
    private readonly string _apiKey;
    private readonly HttpClient _httpClient;

    public GeminiEmbeddingService(
        IOptions<GeminiSettings> settings,
        HttpClient httpClient)
    {
        _apiKey = settings.Value.ApiKey;
        _httpClient = httpClient;
    }

    public async Task<List<float>> GenerateEmbeddingAsync(string text)
    {
        try {

            var url =
     $"https://generativelanguage.googleapis.com/v1beta/models/gemini-embedding-001:embedContent?key={_apiKey}";
            var body = new
            {
                content = new
                {
                    parts = new[]
                    {
                    new
                    {
                        text
                    }
                }
                }
            };

            var json = JsonConvert.SerializeObject(body);

            var response = await _httpClient.PostAsync(
                url,
                new StringContent(json, Encoding.UTF8, "application/json"));

            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();

            dynamic result = JsonConvert.DeserializeObject(responseContent)!;

            var values = result.embedding.values;

            return ((IEnumerable<dynamic>)values)
                .Select(x => (float)x)
                .ToList();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw;
        }
      
    }
}
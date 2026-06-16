using GenAI.Interfaces;
using GenAI.Models;
using Microsoft.AspNetCore.Mvc;

namespace GenAI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;
        private readonly IEmbeddingService _embeddingService;
        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] ChatRequest query)
        {
            var queryEmbedding =
                   await _embeddingService.GenerateEmbeddingAsync(query.Message);
            var results = await _searchService.SearchAsyncChat(queryEmbedding);
            return Ok(results);
        }

    }
}

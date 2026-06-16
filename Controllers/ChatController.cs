using GenAI.Interfaces;
using GenAI.Models;
using Microsoft.AspNetCore.Mvc;

namespace GenAI.Controllers
{
    [ApiController]

    public class ChatController : ControllerBase
    {
      private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }
        [HttpPost("api/v1/[controller]")]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null");
            }
            var response = await _chatService.GetChatResponseAsync(request);
            return Ok(response);
        }
    }
}

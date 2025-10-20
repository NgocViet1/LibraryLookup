using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using MyApp.Services;

namespace MyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] JsonElement body)
        {
            try
            {
                // 1️⃣ Lấy message từ request
                if (!body.TryGetProperty("message", out var messageElement))
                {
                    return BadRequest(new { reply = "Thiếu trường 'message' trong request." });
                }
                
                string message = messageElement.GetString();
                if (string.IsNullOrWhiteSpace(message))
                    return BadRequest(new { reply = "Tin nhắn trống." });

                // 2️⃣ Gọi ChatService để xử lý
                var result = await _chatService.GetChatResponse(message);
                return new JsonResult(new { reply = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { 
                    reply = $"Lỗi hệ thống: {ex.Message}",
                    details = ex.ToString()
                });
            }
        }

    }
}

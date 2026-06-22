using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Microsoft.AspNetCore.Authorization;
namespace API.Controllers
{
    [Route("api/chat")]

    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        // ---------------- HISTORY (Sidebar) ----------------
        [HttpGet("history/{patientId}")]
        public async Task<IActionResult> GetHistory(int patientId)
        {
            var result = await _chatService.GetChatHistoryAsync(patientId);
            return Ok(result);
        }

        // ---------------- GET CHAT MESSAGES ----------------
        [HttpGet("{chatId}/messages")]
        public async Task<IActionResult> GetMessages(int chatId)
        {
            var result = await _chatService.GetChatMessagesAsync(chatId);
            return Ok(result);
        }

        // ---------------- CREATE CHAT ----------------
        [HttpPost("create/{patientId}")]
        public async Task<IActionResult> CreateChat(int patientId)
        {
            var chatId = await _chatService.CreateChatAsync(patientId);
            return Ok(new { chatId });
        }

        // ---------------- RENAME CHAT ----------------
        [HttpPut("rename/{chatId}")]
        public async Task<IActionResult> RenameChat(int chatId, [FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("Title is required");

            var result = await _chatService.RenameChatAsync(chatId, title);

            if (!result)
                return NotFound();

            return Ok();
        }

        // ---------------- DELETE CHAT ----------------
        [HttpDelete("{chatId}")]
        public async Task<IActionResult> DeleteChat(int chatId)
        {
            var result = await _chatService.DeleteChatAsync(chatId);

            if (!result)
                return NotFound();

            return Ok();
        }
    }
}
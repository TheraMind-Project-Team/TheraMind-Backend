using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;

namespace Presentation.Controllers
{
    [ApiController]

    [Route("api/[controller]")]
    public class ChatMessageController : ControllerBase
    {
        private readonly IChatMessageService _chatService;

        public ChatMessageController(IChatMessageService chatService)
        {
            _chatService = chatService;
        }

        // =========================
        // SEND MESSAGE + AI RESPONSE
        // =========================
        [HttpPost("{patientId}/{chatbotId}")]
        public async Task<IActionResult> AddMessage(
            int patientId,
            int chatbotId,
            [FromBody] ChatMessageDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.MessageText))
                return BadRequest("Message is empty");

            var result = await _chatService.AddMessageAsync(dto, patientId, chatbotId);

            return Ok(result);
        }

        // =========================
        // GET CHAT HISTORY
        // =========================
        [HttpGet("{patientId}/{chatbotId}")]
        public async Task<IActionResult> GetMessages(
            int patientId,
            int chatbotId)
        {
            var messages = await _chatService.GetChatMessagesAsync(patientId, chatbotId);

            return Ok(messages);
        }

        // =========================
        // UPDATE MESSAGE
        // =========================
        [HttpPut("{messageId}")]
        public async Task<IActionResult> UpdateMessage(int messageId, [FromBody] ChatMessageDTO dto)
        {
            var result = await _chatService.UpdateMessageAsync(messageId, dto);

            if (!result)
                return NotFound("Message not found");

            return Ok(new { status = "updated" });
        }

        // =========================
        // DELETE MESSAGE
        // =========================
        [HttpDelete("{messageId}")]
        public async Task<IActionResult> DeleteMessage(int messageId)
        {
            var result = await _chatService.DeleteMessageAsync(messageId);

            if (!result)
                return NotFound("Message not found");

            return Ok(new { status = "deleted" });
        }
    }
}
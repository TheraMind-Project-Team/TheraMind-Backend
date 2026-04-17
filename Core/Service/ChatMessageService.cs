using DomainLayer.Contracts;
using DomainLayer.Enums;
using DomainLayer.Models;
using SharedDTO.DataTransferObjects;
using ServiceAbstraction;

namespace Service
{
    public class ChatMessageService : IChatMessageService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRidgeModel _ridgeModel;

        public ChatMessageService(IUnitOfWork unitOfWork, IRidgeModel ridgeModel)
        {
            _unitOfWork = unitOfWork;
            _ridgeModel = ridgeModel;
        }

        public async Task<object> AddMessageAsync(ChatMessageDTO dto, int patientId, int chatbotId)
        {
            var repo = _unitOfWork.Repository<ChatMessage>();

            var patientMessage = new ChatMessage
            {
                ChatbotId = chatbotId,
                PatientId = patientId,
                MessageText = dto.MessageText ?? "",
                SenderType = SenderType.Patient,
                SentAt = DateTime.UtcNow
            };

            await repo.AddAsync(patientMessage);
            await _unitOfWork.SaveChangesAsync();

            var aiResult = await _ridgeModel.PredictAsync(dto.MessageText ?? "");

            var aiMessage = new ChatMessage
            {
                ChatbotId = chatbotId,
                PatientId = patientId,
                MessageText = aiResult.aiReply,
                SenderType = SenderType.AI,
                SentAt = DateTime.UtcNow
            };

            await repo.AddAsync(aiMessage);
            await _unitOfWork.SaveChangesAsync();

            return new
            {
                aiResult.score,
                aiResult.label,
                aiResult.aiReply,
                status = "success"
            };
        }

        public async Task<IEnumerable<ChatMessageDTO>> GetChatMessagesAsync(int patientId, int chatbotId)
        {
            var messages = await _unitOfWork.Repository<ChatMessage>()
                .FindAsync(m => m.PatientId == patientId && m.ChatbotId == chatbotId);

            return messages.Select(m => new ChatMessageDTO
            {
                MessageText = m.MessageText,
                SenderType = m.SenderType.ToString(),
                SentAt = m.SentAt
            });
        }

        public async Task<bool> UpdateMessageAsync(int messageId, ChatMessageDTO dto)
        {
            var repo = _unitOfWork.Repository<ChatMessage>();
            var message = await repo.GetByIdAsync(messageId);

            if (message == null) return false;

            message.MessageText = dto.MessageText ?? "";
            repo.Update(message);

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteMessageAsync(int messageId)
        {
            var repo = _unitOfWork.Repository<ChatMessage>();
            var message = await repo.GetByIdAsync(messageId);

            if (message == null) return false;

            repo.Delete(message);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
using DomainLayer.Contracts;
using DomainLayer.Enums;
using DomainLayer.Models;
using SharedDTO.DataTransferObjects;
using ServiceAbstraction;
using Microsoft.EntityFrameworkCore;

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

            // 1. نداء الـ AI واستلام الكائن
            var aiResult = await _ridgeModel.PredictAsync(dto.MessageText ?? "", patientId.ToString());

            // 2. تخزين رسالة المستخدم
            await repo.AddAsync(new ChatMessage
            {
                ChatbotId = chatbotId,
                PatientId = patientId,
                MessageText = dto.MessageText ?? "",
                SenderType = SenderType.Patient,
                SentAt = DateTime.UtcNow
            });

            // 3. تحديد نص الرد
            string combinedMessage;

            if (aiResult.label == "crisis")
            {
                combinedMessage = aiResult.aiReply ?? "";
            }
            else if (aiResult.label != "in_progress")
            {
                combinedMessage = $"[Assessment Report]\n" +
                                  $"Score: {aiResult.score}/24\n" +
                                  $"Severity: {aiResult.label}\n" +
                                  $"AI Note: {aiResult.aiReply}";
            }
            else
            {
                combinedMessage = aiResult.aiReply ?? "";
            }

            // 4. حفظ رد الـ AI
            await repo.AddAsync(new ChatMessage
            {
                ChatbotId = chatbotId,
                PatientId = patientId,
                MessageText = combinedMessage,
                SenderType = SenderType.AI,
                SentAt = DateTime.UtcNow
            });

            // 5. حفظ كل التغييرات
            await _unitOfWork.SaveChangesAsync();

            // 6. الرد للـ React
            if (aiResult.label == "crisis")
            {
                return new
                {
                    status = "crisis",
                    reply = aiResult.aiReply
                };
            }

            return new
            {
                score = aiResult.score,
                label = aiResult.label,
                aiReply = aiResult.aiReply,
                status = aiResult.label == "in_progress" ? "in_progress" : "ok"
            };
        }

        public async Task<IEnumerable<ChatMessageDTO>> GetChatMessagesAsync(int patientId, int chatbotId)
        {
            var messages = await _unitOfWork.Repository<ChatMessage>()
                .FindAsync(m => m.PatientId == patientId && m.ChatbotId == chatbotId);

            return messages
                .OrderBy(m => m.SentAt)
                .Select(m => new ChatMessageDTO
                {
                    MessageText = m.MessageText,
                    SenderType = m.SenderType == SenderType.Patient ? "user" : "bot",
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

            return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteMessageAsync(int messageId)
        {
            var repo = _unitOfWork.Repository<ChatMessage>();
            var message = await repo.GetByIdAsync(messageId);

            if (message == null) return false;

            repo.Delete(message);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
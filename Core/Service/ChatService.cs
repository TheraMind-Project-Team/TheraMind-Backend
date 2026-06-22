using DomainLayer.Contracts;
using DomainLayer.Enums;
using DomainLayer.Models;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;
using SharedDTO.DataTransferObjects.CRUDChatbot;

namespace Service
{
    public class ChatService : IChatService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ChatService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ---------------- HISTORY ----------------
        public async Task<IEnumerable<ChatbotHistoryDTO>> GetChatHistoryAsync(int patientId)
        {
            var repo = _unitOfWork.Repository<Chatbot>();

            var chats = await repo.FindAsync(c => c.PatientId == patientId);

            return chats
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ChatbotHistoryDTO
                {
                    Id = c.Id,
                    Title = c.Title ?? "New Chat",
                    CreatedAt = c.CreatedAt
                });
        }

        // ---------------- MESSAGES ----------------
        public async Task<IEnumerable<ChatMessageDTO>> GetChatMessagesAsync(int chatId)
        {
            var repo = _unitOfWork.Repository<ChatMessage>();

            var messages = await repo.FindAsync(m => m.ChatbotId == chatId);

            return messages
                .OrderBy(m => m.SentAt)
                .Select(m => new ChatMessageDTO
                {
                    MessageText = m.MessageText,
                    SenderType = m.SenderType.ToString(),
                    SentAt = m.SentAt
                });
        }

        // ---------------- CREATE CHAT ----------------
        public async Task<int> CreateChatAsync(int patientId)
        {
            var repo = _unitOfWork.Repository<Chatbot>();

            var chat = new Chatbot
            {
                PatientId = patientId,
                Title = "New Chat",
                CreatedAt = DateTime.UtcNow
            };

            await repo.AddAsync(chat);
            await _unitOfWork.SaveChangesAsync();

            return chat.Id;
        }

        // ---------------- RENAME CHAT ----------------
        public async Task<bool> RenameChatAsync(int chatId, string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return false;

            var repo = _unitOfWork.Repository<Chatbot>();

            var chat = await repo.GetByIdAsync(chatId);
            if (chat == null) return false;

            chat.Title = title.Trim();

            repo.Update(chat);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        // ---------------- DELETE CHAT ----------------
        public async Task<bool> DeleteChatAsync(int chatId)
        {
            var chatRepo = _unitOfWork.Repository<Chatbot>();
            var msgRepo = _unitOfWork.Repository<ChatMessage>();

            var chat = await chatRepo.GetByIdAsync(chatId);
            if (chat == null) return false;

            // تحسين: تحميل الرسائل مرة واحدة
            var messages = await msgRepo.FindAsync(m => m.ChatbotId == chatId);

            if (messages.Any())
            {
                foreach (var message in messages)
                {
                    msgRepo.Delete(message);
                }
            }

            chatRepo.Delete(chat);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
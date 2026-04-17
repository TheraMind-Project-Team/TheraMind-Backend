using SharedDTO.DataTransferObjects;

namespace ServiceAbstraction
{
    public interface IChatMessageService
    {
        Task<IEnumerable<ChatMessageDTO>> GetChatMessagesAsync(int patientId, int chatbotId);
        Task<object> AddMessageAsync(ChatMessageDTO dto, int patientId, int chatbotId);

        Task<bool> UpdateMessageAsync(int messageId, ChatMessageDTO dto);

        Task<bool> DeleteMessageAsync(int messageId);
    }
}
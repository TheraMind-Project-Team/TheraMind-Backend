using SharedDTO.DataTransferObjects;
using SharedDTO.DataTransferObjects.CRUDChatbot;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAbstraction
{
    public interface IChatService
    {
        // History (Sidebar)
        Task<IEnumerable<ChatbotHistoryDTO>> GetChatHistoryAsync(int patientId);

        // Messages inside chat
        Task<IEnumerable<ChatMessageDTO>> GetChatMessagesAsync(int chatId);

        // CRUD Chat
        Task<int> CreateChatAsync(int patientId);
        Task<bool> RenameChatAsync(int chatId, string title);
        Task<bool> DeleteChatAsync(int chatId);
    }
}

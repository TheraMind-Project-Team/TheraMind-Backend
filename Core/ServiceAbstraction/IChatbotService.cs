using SharedDTO.DataTransferObjects.Chatbot;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAbstraction
{
    public interface IChatbotService
    {
        Task<IEnumerable<ChatbotDTO>> GetByPatientIdAsync(int patientId);

        Task<ChatbotDTO?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateChatbotDTO dto);

        Task<bool> UpdateAsync(int id, UpdateChatbotDTO dto);

        Task<bool> DeleteAsync(int id);
    }
}

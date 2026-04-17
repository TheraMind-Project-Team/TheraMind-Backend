using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects.Chatbot
{
    public class ChatbotDTO
    {
        public int Id { get; set; }
        public string? Title { get; set; } = null!;
        public int PatientId { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects.CRUDChatbot
{
    public class ChatbotHistoryDTO
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}

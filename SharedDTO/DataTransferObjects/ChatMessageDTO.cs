using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects
{
     public class ChatMessageDTO
    {
        public string? MessageText { get; set; }
        public string? AudioPath { get; set; }
        public string SenderType { get; set; } = null!;
        public DateTime? SentAt { get; set; }
    }
}

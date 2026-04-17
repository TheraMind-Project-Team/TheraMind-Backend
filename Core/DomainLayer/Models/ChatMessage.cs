using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DomainLayer.Models
{
    public class ChatMessage : BaseEntity
    {
        public int ChatbotId { get; set; }   // FK 🔥

        public SenderType SenderType { get; set; }

        public string? MessageText { get; set; }
        public string? AudioPath { get; set; }

        public DateTime? SentAt { get; set; }

        public int PatientId { get; set; }

        public Chatbot Chatbot { get; set; } = null!;
    }
}

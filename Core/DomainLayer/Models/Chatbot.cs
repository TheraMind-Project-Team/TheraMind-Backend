using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DomainLayer.Models
{
 public class Chatbot : BaseEntity
    {
        public string? Title { get; set; } = null!;
        public int PatientId { get; set; }
        public DateTime? CreatedAt { get; set; }

        public Patient Patient { get; set; } = null!;

        // 1 : M
        public ICollection<ChatMessage> Messages { get; set; }
            = new List<ChatMessage>();
    }
}

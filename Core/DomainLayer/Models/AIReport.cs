using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DomainLayer.Models
{
    public class AIReport:BaseEntity
    {
        public int PatientId { get; set; } // fk
        public DateTime? CreatedAt { get; set; }
        public string Severity { get; set; } = null!;
        public int? chatId { get; set; } // fk (if report from chatbot)
        public int? SessionId { get; set; } // fk (if report from robot session)
        public decimal? RiskScore { get; set; } // disease percentage
        public string? Notes { get; set; }
        public Patient Patient { get; set; } = null!; // Navigation property
    }
}

using DomainLayer.Enums;
using System;

namespace DomainLayer.Models
{
    public class RobotMessages : BaseEntity
    {
        // Session relation
        public int RobotSessionId { get; set; }
        public RobotSession RobotSession { get; set; } = null!;

        //  Who sent the message (AI or Patient)
        public SenderType SenderType { get; set; }

        //  Text (Whisper output or AI text)
        public string Text { get; set; } = null!;

        //  Audio file path (AI TTS or Patient recording)
        public string? AudioPath { get; set; }

        //  Optional per-message analysis score
        public double? SeverityScore { get; set; }

        //  Time of message
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
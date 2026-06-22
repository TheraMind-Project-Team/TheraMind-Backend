using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedDTO.DataTransferObjects.Avatar
{
    public class AvatarResponseDTO
    {
        public string EllieSpeechText { get; set; } = null!;
        public string? PatientTranscription { get; set; }
        public bool IsSessionEnded { get; set; }
        public string? CurrentSeverity { get; set; }
        public decimal? PhqEstimate { get; set; }
        public string? Phase { get; set; }
        public int Turn { get; set; }

        // فقط لما IsSessionEnded = true
        public string? RiskScore { get; set; }
        public string? SeverityDegree { get; set; }
        public decimal? PhqFinal { get; set; }
        public decimal? VoiceScore { get; set; }
        public decimal? TextScore { get; set; }
        public int? TotalTurns { get; set; }
    }
}
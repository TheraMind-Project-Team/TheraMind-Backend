namespace SharedDTO.DataTransferObjects.Avatar
{
    public class AvatarIntegrationModel
    {
        public string ellieSpeechText { get; set; } = null!;
        public string? patientTranscription { get; set; }
        public bool isSessionEnded { get; set; }
        public string? stopReason { get; set; }
        public string? currentSeverity { get; set; }
        public decimal? phqEstimate { get; set; }
        public int turn { get; set; }
        public string? phase { get; set; }


        public string? riskScore { get; set; }
        public string? severityDegree { get; set; }
        public decimal? phqFinal { get; set; }
        public decimal? voiceScore { get; set; }
        public decimal? textScore { get; set; }
        public string? aiNote { get; set; }
        public int? totalTurns { get; set; }
    }
}
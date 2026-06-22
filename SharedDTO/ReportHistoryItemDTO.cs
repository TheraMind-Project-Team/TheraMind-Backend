namespace SharedDTO.DataTransferObjects.Avatar
{
    public class ReportHistoryItemDTO
    {
        public int Id { get; set; }
        public DateTime? StartedAt { get; set; }
        public double? Score { get; set; }        // الراو سكور الأصلي
        public int ScorePercent { get; set; }      // جاهز للعرض كنسبة %
        public string Degree { get; set; } = "Minimal or none";
    }
}
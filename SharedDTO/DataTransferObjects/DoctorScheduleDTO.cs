namespace SharedDTO.DataTransferObjects
{
    public class DoctorScheduleDTO
    {
        public string DayOfWeek { get; set; } = null!;
        public string TimeOfDay { get; set; } = null!;  // ✅ string مش int
        public string StartTime { get; set; } = null!;
        public string EndTime { get; set; } = null!;
        public string SessionType { get; set; } = null!;
    }
}
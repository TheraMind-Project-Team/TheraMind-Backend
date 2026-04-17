using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects
{
    public class DoctorScheduleDTO
    {
        public string DayOfWeek { get; set; } = null!; // enum → string
        public string TimeOfDay { get; set; } = null!; // enum → string
        public string StartTime { get; set; } = null!; // TimeOnly → string
        public string EndTime { get; set; } = null!;   // TimeOnly → string
        public string SessionType { get; set; } = null!;
    }
}

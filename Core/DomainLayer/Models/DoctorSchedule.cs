using DomainLayer.Enums;
using System;

namespace DomainLayer.Models
{
    // Doctor Availability
    public class DoctorSchedule : BaseEntity
    {
        public int DoctorId { get; set; } // fk
        public Day DayOfWeek { get; set; } // enum
        public Time TimeOfDay { get; set; } //enum Morning / Evening / Afternoon
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public SessionType SessionType { get; set; }
        public Doctor Doctor { get; set; } = null!;
    }
}
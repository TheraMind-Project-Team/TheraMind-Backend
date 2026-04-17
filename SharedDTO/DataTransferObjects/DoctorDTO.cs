using System;
using System.Collections.Generic;

namespace SharedDTO.DataTransferObjects
{
    public class DoctorDTO
    {
        public string FName { get; set; } = null!;
        public string LName { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? Bio { get; set; }
        public string? PhotoURL { get; set; }
        public DateOnly BirthDate { get; set; }
        public int Age { get; set; }
        public string Specialty { get; set; } = null!;
        public int? YearsOfExperience { get; set; }
        public string Qualification { get; set; } = null!;
        public decimal? OnlinePrice { get; set; }
        public decimal? OfflinePrice { get; set; }

        // Doctor Schedule
        public List<DoctorScheduleDTO> Schedules { get; set; } = new();
    }
}
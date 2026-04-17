using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Models
{
   public class Doctor:BaseEntity
    {
        public string FName { get; set; } = null!;
        public string LName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public UserRole Role { get; set; }
        public UserGender Gender { get; set; }
        public string PhoneNumber { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string City { get; set; } = null!;
        public string? bio { get; set; } = null!;
        public string? PhotoURL { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public string? address { set; get; } = null!;
        public DateTime? CreatedAt { set; get; }
        public string Specialty { set; get; } = null!;
        public int? YearsOfExperience { get; set; }
        public string Qualification { set; get; } = null!;
        public string License { set; get; } = null!;
        public decimal? Online_Price { set; get; }
        public decimal? Offline_Price { set; get; }
        // Navigation property 
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        // Navigation property 
        public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
    }
}

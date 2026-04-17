using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Models
{
    public class Patient : BaseEntity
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
        public string? MedicalHistory { get; set; } = null!;
        public string? Symptoms { get; set; } = null!;
        public string? PreviousDiagnosis { get; set; } = null!;
        public string? Notes { get; set; } = null!;
        // Navigation property 1:M relationship between patient and report
        public ICollection<AIReport> AIReports { get; set; } = new List<AIReport>();
        // Navigation property 1:M relationship between patient and appointment
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        // Navigation property 1:M relationship between patient and chatbots
        public ICollection<Chatbot> Chatbots { get; set; } = new List<Chatbot>();
        // Navigation property 1:M relationship between patient and RobotSessions
        public ICollection<RobotSession> RobotSessions { get; set; } = new List<RobotSession>();

    }
}

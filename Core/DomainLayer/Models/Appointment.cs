using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Models
{
   public class Appointment : BaseEntity
    {
        public int PatientId { get; set; } // fk
        public int DoctorId { get; set; }  // fk
        public DateTime AppointmentDate { get; set; }
        public SessionType SessionType { get; set; } // online or offline
        public DateTime? SentAt { get; set; }
        public AppointmentStatus? Status { get; set; }
        public string? Notes { get; set; } = null!;
        public Patient Patient { get; set; } = null!; // Navigation property
        public Doctor Doctor { get; set; } = null!; // Navigation property
    }
}

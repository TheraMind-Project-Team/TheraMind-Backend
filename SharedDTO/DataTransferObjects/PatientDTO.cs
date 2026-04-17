using System;
using System.Collections.Generic;
using System.Text;

namespace SharedDTO.DataTransferObjects
{
    public class PatientDTO
    {
        public string FName { get; set; } = null!;
        public string LName { get; set; } = null!;
        public string Role { get; set; }=null!;
        public string Gender { get; set; }=null!;
        public string PhoneNumber { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string City { get; set; } = null!;
        public string? bio { get; set; } = null!;
        public string? PhotoURL { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public string? address { set; get; } = null!;
        public int Age { get; set; }
        public string? MedicalHistory { get; set; } = null!;
        public string? Symptoms { get; set; } = null!;
        public string? PreviousDiagnosis { get; set; } = null!;
        public string? Notes { get; set; } = null!;
    }
}

using DomainLayer.Enums;

namespace SharedDTO.DataTransferObjects.IdentityDTOs
{
    public class RegisterDTO
    {
        // ================= Common =================
        public string FName { get; set; } = null!;
        public string LName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;

        public UserRole Role { get; set; }
        public UserGender Gender { get; set; }

        public string PhoneNumber { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string City { get; set; } = null!;

        public string? Bio { get; set; }
        public DateOnly BirthDate { get; set; }
        public string? Address { get; set; }

        // --- الصور كـ URL String بدل IFormFile ---
        public string? PhotoURL { get; set; }
        public string? LicenseURL { get; set; }

        // ================= Doctor only =================
        public string? Specialty { get; set; }
        public decimal? OnlinePrice { get; set; }
        public decimal? OfflinePrice { get; set; }
        public string? Qualification { get; set; }
        public int? YearsOfExperience { get; set; }

        // المواعيد (JSON String)
        public string? Schedules { get; set; }

        // ================= Patient only =================
        public string? MedicalHistory { get; set; }
        public string? Symptoms { get; set; }
        public string? PreviousDiagnosis { get; set; }
        public string? Notes { get; set; }
    }
}

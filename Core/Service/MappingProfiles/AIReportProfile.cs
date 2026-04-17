using AutoMapper;
using DomainLayer.Models;
using SharedDTO.DataTransferObjects;

public class AIReportProfile : Profile
{
    public AIReportProfile()
    {
        // =========================
        // LIST
        // =========================
        CreateMap<AIReport, AIReportListDTO>()
            .ForMember(d => d.RiskScore,
                o => o.MapFrom(s => s.RiskScore ?? 0m))
            .ForMember(d => d.CreatedAt,
                o => o.MapFrom(s => s.CreatedAt ?? DateTime.UtcNow));

        // =========================
        // DETAILS
        // =========================
        CreateMap<AIReport, AIReportDetailsDTO>()
            .ForMember(d => d.RiskScore,
                o => o.MapFrom(s => s.RiskScore ?? 0m))
            .ForMember(d => d.CreatedAt,
                o => o.MapFrom(s => s.CreatedAt ?? DateTime.UtcNow))
            .ForMember(d => d.Patient,
                o => o.MapFrom(s => s.Patient));

        // =========================
        // PATIENT
        // =========================
        CreateMap<Patient, PatientReportDTO>()
            .ForMember(d => d.FullName,
                o => o.MapFrom(s => s.FName + " " + s.LName))

            .ForMember(d => d.Gender,
                o => o.MapFrom(s => s.Gender.ToString()))

            .ForMember(d => d.Age,
                o => o.MapFrom(s =>
                    DateTime.Now.Year - s.BirthDate.Year));
    }
}
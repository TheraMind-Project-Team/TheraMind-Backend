using AutoMapper;
using DomainLayer.Models;
using SharedDTO.DataTransferObjects;
using System;

public class DoctorProfile : Profile
{
    public DoctorProfile()
    {
        // 1. Mapping for Full Profile
        CreateMap<Doctor, DoctorDTO>()
            .ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.OnlinePrice,
                opt => opt.MapFrom(src => src.Online_Price))
            .ForMember(dest => dest.OfflinePrice,
                opt => opt.MapFrom(src => src.Offline_Price))
            .ForMember(dest => dest.PhotoURL,
                opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.PhotoURL)
                        ? "https://localhost:7151/default-avatar.png" // حط صورة افتراضية بدل الـ null
                        : $"https://localhost:7151/{src.PhotoURL.TrimStart('/')}"))
            .ForMember(dest => dest.Age,
                opt => opt.MapFrom(src =>
                    DateTime.UtcNow.Year - src.BirthDate.Year -
                    (DateTime.UtcNow.DayOfYear < src.BirthDate.DayOfYear ? 1 : 0)))
            .ForMember(dest => dest.Schedules,
                opt => opt.MapFrom(src => src.Schedules));

        // 2. Mapping for Search (The one causing Error 500)
        CreateMap<Doctor, DoctorSearchDTO>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src =>
                    $"{(src.FName ?? "").Trim()} {(src.LName ?? "").Trim()}".Trim())) // حماية من الـ null
            .ForMember(dest => dest.Specialty,
                opt => opt.MapFrom(src => src.Specialty ?? "General Specialist")) // حماية من الـ null
            .ForMember(dest => dest.PhotoURL,
                opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.PhotoURL)
                        ? null
                        : $"https://localhost:7151/{src.PhotoURL.TrimStart('/')}"));

        // 3. Mapping for Schedule
        CreateMap<DoctorSchedule, DoctorScheduleDTO>()
            .ForMember(dest => dest.DayOfWeek,
                opt => opt.MapFrom(src => src.DayOfWeek.ToString()))
            .ForMember(dest => dest.TimeOfDay,
                opt => opt.MapFrom(src => src.TimeOfDay.ToString()))
            .ForMember(dest => dest.SessionType,
                opt => opt.MapFrom(src => src.SessionType.ToString()));
    }
}
using AutoMapper;
using DomainLayer.Enums;
using DomainLayer.Models;
using SharedDTO.DataTransferObjects;
using SharedDTO.DataTransferObjects.IdentityDTOs;

namespace Application.Mapping
{
    public class AuthMappingProfile : Profile
    {
        public AuthMappingProfile()
        {
            // ✅ Map المواعيد
            CreateMap<DoctorScheduleDTO, DoctorSchedule>()
                .ForMember(dest => dest.DayOfWeek,
                    opt => opt.MapFrom(src => Enum.Parse<Day>(src.DayOfWeek, true)))
                .ForMember(dest => dest.SessionType,
                    opt => opt.MapFrom(src => Enum.Parse<SessionType>(src.SessionType.Replace("-", ""), true)))
                .ForMember(dest => dest.TimeOfDay,
                    opt => opt.MapFrom(src => Enum.Parse<Time>(src.TimeOfDay, true)))
                .ForMember(dest => dest.StartTime,
                    opt => opt.MapFrom(src => TimeOnly.Parse(src.StartTime)))
                .ForMember(dest => dest.EndTime,
                    opt => opt.MapFrom(src => TimeOnly.Parse(src.EndTime)));

            // Map الدكتور
            CreateMap<RegisterDTO, Doctor>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.PhotoURL, opt => opt.Ignore())
                .ForMember(dest => dest.License, opt => opt.Ignore())
                .ForMember(dest => dest.Schedules, opt => opt.Ignore())
                .ForMember(dest => dest.Online_Price, opt => opt.MapFrom(src => src.OnlinePrice))
                .ForMember(dest => dest.Offline_Price, opt => opt.MapFrom(src => src.OfflinePrice));

            // Map المريض
            CreateMap<RegisterDTO, Patient>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.PhotoURL, opt => opt.Ignore());
        }
    }
}
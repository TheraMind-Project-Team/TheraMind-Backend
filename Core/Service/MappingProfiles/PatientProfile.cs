using DomainLayer.Models;
using SharedDTO.DataTransferObjects;
using AutoMapper;
using System;

namespace Service.MappingProfiles
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, PatientDTO>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender.ToString()))

                .ForMember(dest => dest.PhotoURL,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrEmpty(src.PhotoURL)
                            ? null
                            : $"https://localhost:7151/{src.PhotoURL}"))

                // Calculate age automatically
                .ForMember(dest => dest.Age,
                    opt => opt.MapFrom(src =>
                        DateTime.UtcNow.Year - src.BirthDate.Year
                        - ((DateTime.UtcNow.Month < src.BirthDate.Month ||
                           (DateTime.UtcNow.Month == src.BirthDate.Month &&
                            DateTime.UtcNow.Day < src.BirthDate.Day)) ? 1 : 0)
                    ));
        }
    }
}
using AutoMapper;
using DomainLayer.Models;
using Microsoft.Extensions.Configuration;
using SharedDTO.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Text;
namespace Service.MappingProfiles
{
    public class DoctorURLResolver(IConfiguration _Configuration) : IValueResolver<Doctor, DoctorDTO, string>
    {
        public string Resolve(Doctor source, DoctorDTO destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PhotoURL))
                return string.Empty;
            else
            {
                var URL = $"{_Configuration.GetSection("URLs")["BaseUrl"]}{source.PhotoURL}";
                return URL;
            }
        }
    }
}

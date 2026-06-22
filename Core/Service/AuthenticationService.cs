using AutoMapper;
using BCrypt.Net;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Contracts;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;
using SharedDTO.DataTransferObjects.IdentityDTOs;
using System.Text.Json;

namespace Service
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IUnitOfWork unitOfWork, IMapper mapper, ITokenService tokenService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _tokenService = tokenService;
        }

        public async Task<UserDTO?> RegisterAsync(RegisterDTO dto)
        {
            // 1. فحص وجود الإيميل
            var doctorExists = (await _unitOfWork.Repository<Doctor>().FindAsync(x => x.Email == dto.Email)).Any();
            var patientExists = (await _unitOfWork.Repository<Patient>().FindAsync(x => x.Email == dto.Email)).Any();
            if (doctorExists || patientExists) return null;

            if (dto.Role == UserRole.Doctor)
            {
                var doctor = _mapper.Map<Doctor>(dto);

                doctor.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
                doctor.PhotoURL = dto.PhotoURL;
                doctor.License = dto.LicenseURL;

                if (!string.IsNullOrEmpty(dto.Schedules))
                {
                    try
                    {
                        var scheduleList = JsonSerializer.Deserialize<List<DoctorScheduleDTO>>(dto.Schedules.Trim(), new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        if (scheduleList != null)
                            doctor.Schedules = _mapper.Map<List<DoctorSchedule>>(scheduleList);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Schedules Error: {ex.Message}");
                    }
                }

                await _unitOfWork.Repository<Doctor>().AddAsync(doctor);
                await _unitOfWork.SaveChangesAsync();

                var token = _tokenService.CreateToken(doctor.Id, doctor.Email, "Doctor");
                return new UserDTO { Email = doctor.Email, DisplayName = $"{doctor.FName} {doctor.LName}", Token = token, Role = "Doctor" };
            }

            // --- حالة المريض ---
            var patient = _mapper.Map<Patient>(dto);
            patient.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            patient.PhotoURL = dto.PhotoURL;

            await _unitOfWork.Repository<Patient>().AddAsync(patient);
            await _unitOfWork.SaveChangesAsync();

            var pToken = _tokenService.CreateToken(patient.Id, patient.Email, "Patient");
            return new UserDTO { Email = patient.Email, DisplayName = $"{patient.FName} {patient.LName}", Token = pToken, Role = "Patient" };
        }

        public async Task<UserDTO?> LoginAsync(LoginDTO dto)
        {
            // دور في الدكاترة
            var doctors = await _unitOfWork.Repository<Doctor>().FindAsync(x => x.Email == dto.Email);
            var doctor = doctors.FirstOrDefault();
            if (doctor != null)
            {
                if (!BCrypt.Net.BCrypt.Verify(dto.Password, doctor.Password))
                    return null;

                var token = _tokenService.CreateToken(doctor.Id, doctor.Email, "Doctor");
                return new UserDTO { Email = doctor.Email, DisplayName = $"{doctor.FName} {doctor.LName}", Token = token, Role = "Doctor" };
            }

            // دور في المرضى
            var patients = await _unitOfWork.Repository<Patient>().FindAsync(x => x.Email == dto.Email);
            var patient = patients.FirstOrDefault();
            if (patient != null)
            {
                if (!BCrypt.Net.BCrypt.Verify(dto.Password, patient.Password))
                    return null;

                var pToken = _tokenService.CreateToken(patient.Id, patient.Email, "Patient");
                return new UserDTO { Email = patient.Email, DisplayName = $"{patient.FName} {patient.LName}", Token = pToken, Role = "Patient" };
            }

            return null;
        }
    }
}

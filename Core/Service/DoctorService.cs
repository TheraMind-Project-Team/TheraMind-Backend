using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Service
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DoctorService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorSearchDTO>> GetDoctorsForSearchAsync()
        {
            try
            {
       
                var doctors = await _unitOfWork.Repository<Doctor>().GetAllAsync();

    
                if (doctors == null || !doctors.Any())
                    return new List<DoctorSearchDTO>();

    
                var mappedResults = _mapper.Map<IEnumerable<DoctorSearchDTO>>(doctors);

                return mappedResults ?? new List<DoctorSearchDTO>();
            }
            catch (Exception ex)
            {
     
                throw new Exception($"Mapping Error in Search: {ex.Message}");
            }
        }

        public async Task<DoctorDTO?> GetDoctorByIdAsync(int id)
        {
            if (id <= 0) return null;

            try
            {
    
                var doctor = await _unitOfWork.Repository<Doctor>()
                    .GetByIdWithIncludesAsync(id, d => d.Schedules);

                if (doctor == null) return null;

                return _mapper.Map<DoctorDTO>(doctor);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error mapping full profile: {ex.Message}");
            }
        }
    }
}
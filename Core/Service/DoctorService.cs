using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;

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

        // =========================
        // GET PROFILE
        // =========================
        public async Task<DoctorDTO?> GetDoctorByIdAsync(int id)
        {
            var doctor = await _unitOfWork.Repository<Doctor>()
                .GetByIdWithIncludesAsync(id, d => d.Schedules);

            if (doctor == null)
                return null;

            return _mapper.Map<DoctorDTO>(doctor);
        }

        // =========================
        // SEARCH
        // =========================
        public async Task<IEnumerable<DoctorSearchDTO>> GetDoctorsForSearchAsync()
        {
            var doctors = await _unitOfWork.Repository<Doctor>().GetAllAsync();

            return _mapper.Map<IEnumerable<DoctorSearchDTO>>(doctors);
        }
    }
}
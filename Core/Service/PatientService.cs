using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;
using System.Threading.Tasks;

namespace Service
{
    public class PatientService : IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PatientService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PatientDTO?> GetPatientByIdAsync(int id)
        {
            var patient = await _unitOfWork
                .Repository<Patient>()
                .GetByIdAsync(id);

            if (patient == null)
                return null;

            return _mapper.Map<PatientDTO>(patient);
        }
    }
}

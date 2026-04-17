using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;

namespace Service
{
    public class AIReportService : IAIReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AIReportService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        //Create
        public async Task<AIReportDetailsDTO> AddReportAsync(int patientId, CreateAIReportDTO dto)
        {
            var report = new AIReport
            {
                PatientId = patientId,
                Severity = dto.Severity,
                RiskScore = dto.RiskScore,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<AIReport>().AddAsync(report);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<AIReportDetailsDTO>(report);
        }

    
        public async Task<AIReportDetailsDTO> GetReportByIdAsync(int reportId)
        {
            var report = (await _unitOfWork.Repository<AIReport>()
                .FindAsync(r => r.Id == reportId))
                .FirstOrDefault();

            if (report == null)
                throw new Exception("Report not found");

            return _mapper.Map<AIReportDetailsDTO>(report);
        }

     
        public async Task<IEnumerable<AIReportListDTO>> GetPatientHistoryAsync(int patientId)
        {
            var reports = await _unitOfWork.Repository<AIReport>()
                .FindAsync(r => r.PatientId == patientId);

            return _mapper.Map<IEnumerable<AIReportListDTO>>(reports);
        }
    }
}
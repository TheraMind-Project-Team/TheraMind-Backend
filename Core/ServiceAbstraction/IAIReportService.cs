using SharedDTO.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceAbstraction
{
    public interface IAIReportService
    {
        Task<AIReportDetailsDTO> AddReportAsync(int patientId, CreateAIReportDTO dto);

        Task<AIReportDetailsDTO> GetReportByIdAsync(int reportId);

        Task<IEnumerable<AIReportListDTO>> GetPatientHistoryAsync(int patientId);
    }
}

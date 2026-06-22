using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;

namespace API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class AIReportsController : ControllerBase
    {
        private readonly IAIReportService _reportService;

        public AIReportsController(IAIReportService reportService)
        {
            _reportService = reportService;
        }

        // =========================
        // ➕ Create Report
        // =========================
        [HttpPost("patient/{patientId}")]
        public async Task<IActionResult> CreateReport(int patientId, [FromBody] CreateAIReportDTO dto)
        {
            var result = await _reportService.AddReportAsync(patientId, dto);
            return Ok(result);
        }

        // =========================
        // 📄 Get Report By Id
        // =========================
        [HttpGet("{reportId}")]
        public async Task<IActionResult> GetReportById(int reportId)
        {
            var result = await _reportService.GetReportByIdAsync(reportId);
            return Ok(result);
        }

        // =========================
        // 📜 Patient History
        // =========================
        [HttpGet("patient/{patientId}/history")]
        public async Task<IActionResult> GetPatientHistory(int patientId)
        {
            var result = await _reportService.GetPatientHistoryAsync(patientId);
            return Ok(result);
        }
    }
}
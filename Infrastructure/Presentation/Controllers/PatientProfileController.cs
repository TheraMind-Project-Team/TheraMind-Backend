using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class PatientProfileController : ControllerBase
    {
        private readonly IPatientService _patientService;

        // Dependency Injection
        public PatientProfileController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        // GET: api/PatientProfile/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientDTO>> GetPatientById(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);

            if (patient == null)
                return NotFound();

            return Ok(patient);
        }
    }
}
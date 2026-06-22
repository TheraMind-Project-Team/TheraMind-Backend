using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [Authorize] // Secure all endpoints by default
    [ApiController]
    public class DoctorProfileController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorProfileController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // ============================================================
        // 1. Search Doctors (Accessible to everyone - AllowAnonymous)
        // Fixes 401 Unauthorized and 500 errors for Autocomplete
        // ============================================================
        [AllowAnonymous]
        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<DoctorSearchDTO>>> GetDoctorsForSearch()
        {
            try
            {
                var doctors = await _doctorService.GetDoctorsForSearchAsync();

                // Always return a list (even if empty) to prevent React crashes
                return Ok(doctors ?? new List<DoctorSearchDTO>());
            }
            catch (Exception ex)
            {
                // Return detailed error instead of a generic 500
                return StatusCode(500, new
                {
                    message = "Server error occurred while fetching the search list",
                    error = ex.Message
                });
            }
        }

        // ============================================================
        // 2. Personal Profile (Based on Token)
        // ============================================================
        [HttpGet("me")]
        public async Task<ActionResult<DoctorDTO>> GetMyProfile()
        {
            try
            {
                // Ensure "userId" matches the key used during Token generation
                var userIdClaim = User.FindFirst("userId")?.Value
                                  ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdClaim))
                    return Unauthorized(new { message = "User ID not found in token" });

                if (!int.TryParse(userIdClaim, out int myId))
                    return BadRequest(new { message = "Invalid User ID format" });

                var doctor = await _doctorService.GetDoctorByIdAsync(myId);

                if (doctor == null)
                    return NotFound(new { message = "Could not find your profile data" });

                return Ok(doctor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching personal profile", error = ex.Message });
            }
        }

        // ============================================================
        // 3. Get Doctor Profile by ID
        // ============================================================
        [AllowAnonymous] // Open for patients to view doctor details
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DoctorDTO>> GetDoctorById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid Doctor ID" });

            try
            {
                var doctor = await _doctorService.GetDoctorByIdAsync(id);

                if (doctor == null)
                    return NotFound(new { message = $"Doctor with ID {id} not found" });

                return Ok(doctor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching doctor details", error = ex.Message });
            }
        }
    }
}
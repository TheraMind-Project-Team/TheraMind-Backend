using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorProfileController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorProfileController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // 1. تعديل البحث: نضمن إنه يرجع Ok دايماً حتى لو مفيش نتائج
        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<DoctorSearchDTO>>> GetDoctorsForSearch()
        {
            var doctors = await _doctorService.GetDoctorsForSearchAsync();

            // لو الـ Service رجعت null، بنرجع لستة فاضية بدل NotFound
            // ده بيخلي الـ React يحس إن البحث شغال بس مفيش دكاترة بالاسم ده
            if (doctors == null)
                return Ok(new List<DoctorSearchDTO>());

            return Ok(doctors);
        }

        // 2. تعديل البروفايل: إضافة تأمين للـ ID
        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorDTO>> GetDoctorById(int id)
        {
            // تأمين ضد الـ IDs غير المنطقية
            if (id <= 0)
                return BadRequest(new { message = "Invalid Doctor ID" });

            var doctor = await _doctorService.GetDoctorByIdAsync(id);

            if (doctor == null)
                return NotFound(new { message = $"Doctor with ID {id} was not found" });

            return Ok(doctor);
        }
    }
}
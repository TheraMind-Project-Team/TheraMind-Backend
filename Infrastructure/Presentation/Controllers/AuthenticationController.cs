using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects.IdentityDTOs;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authService;

        public AuthenticationController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
        {
            Console.WriteLine("=== [DEBUG] Register Request Received ===");

            try
            {
                if (dto == null)
                {
                    Console.WriteLine("=== [DEBUG] DTO is NULL! ===");
                    return BadRequest("Data is null");
                }

                Console.WriteLine($"=== [DEBUG] Processing User: {dto.Email}, Role: {dto.Role} ===");

                if (!string.IsNullOrEmpty(dto.PhotoURL))
                    Console.WriteLine($"=== [DEBUG] Photo URL: {dto.PhotoURL} ===");
                else
                    Console.WriteLine("=== [DEBUG] No Photo URL provided. ===");

                var result = await _authService.RegisterAsync(dto);

                if (result == null)
                {
                    Console.WriteLine("=== [DEBUG] Result is NULL (User might already exist) ===");
                    return BadRequest("Registration failed: Email already exists.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("**************************************************");
                Console.WriteLine("FATAL ERROR IN CONTROLLER:");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                Console.WriteLine("**************************************************");

                return StatusCode(500, new { error = ex.Message, details = ex.InnerException?.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                if (result == null) return BadRequest(new { message = "Invalid Email or Password" });
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Login Error: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }
    }
}

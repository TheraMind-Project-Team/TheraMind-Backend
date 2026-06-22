using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForgotPasswordController : ControllerBase
    {
        // هننادي الـ Manager بدلاً من الـ Service مباشرة
        private readonly IServiceManager _serviceManager;

        public ForgotPasswordController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpPost("send-code")]
        public async Task<IActionResult> SendCode([FromBody] ForgotPasswordDto model)
        {
            // بنادي الخدمة من جوه الـ Manager
            var result = await _serviceManager.ForgotPasswordService.SendResetCodeAsync(model.Email);
            if (result) return Ok(new { message = "تم إرسال كود التحقق بنجاح" });

            return BadRequest(new { message = "فشل إرسال الكود، تأكد من الإيميل" });
        }

        [HttpPost("verify-code")]
        public async Task<IActionResult> VerifyCode([FromBody] VerifyCodeDto model)
        {
            var isValid = await _serviceManager.ForgotPasswordService.VerifyResetCodeAsync(model);
            if (isValid) return Ok(new { message = "الكود صحيح، يمكنك الآن تغيير كلمة السر" });

            return BadRequest(new { message = "الكود غير صحيح أو انتهت صلاحيته" });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            if (model.NewPassword != model.ConfirmPassword)
                return BadRequest(new { message = "كلمات السر غير متطابقة" });

            // هنا بقى التغيير اللي هيسمع في الداتابيز بجد
            var result = await _serviceManager.ForgotPasswordService.ExecuteResetPasswordAsync(model);
            if (result) return Ok(new { message = "تم تغيير كلمة السر بنجاح" });

            return BadRequest(new { message = "حدث خطأ أثناء تغيير كلمة السر" });
        }
    }
}
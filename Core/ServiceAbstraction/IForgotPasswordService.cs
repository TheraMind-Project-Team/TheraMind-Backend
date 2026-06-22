using SharedDTO.DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IForgotPasswordService
    {
        // إرسال كود التحقق للإيميل
        Task<bool> SendResetCodeAsync(string email);

        // التأكد من أن الكود الذي أدخله المستخدم صحيح ولم تنتهِ صلاحيته
        Task<bool> VerifyResetCodeAsync(VerifyCodeDto model);

        // الخطوة النهائية: تغيير الباسورد في جدول المستخدمين
        Task<bool> ExecuteResetPasswordAsync(ResetPasswordDto model);
    }
}

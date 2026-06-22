using BCrypt.Net;
using DomainLayer.Contracts;
using DomainLayer.Models;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Service
{
    public class ForgotPasswordService : IForgotPasswordService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public ForgotPasswordService(IUnitOfWork unitOfWork, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }

        public async Task<bool> SendResetCodeAsync(string email)
        {
            var code = new Random().Next(100000, 999999).ToString();

            var token = new PasswordResetToken
            {
                Email = email,
                Code = code,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow,
                UserType = "User"
            };

            await _unitOfWork.Repository<PasswordResetToken>().AddAsync(token);
            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (result)
            {
                // استخدام الرابط المباشر المضمون
                string htmlMessage = $@"
                    <div style='direction: rtl; font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e0e0e0; border-radius: 15px; max-width: 450px; margin: auto; background-color: #ffffff;'>
                        <div style='text-align: center; margin-bottom: 25px;'>
                            <img src='https://i.ibb.co/S4NBL7Lf/Logo.png' alt='MentaCare Logo' style='width: 130px; height: auto;' />
                            <h2 style='color: #2c3e50; margin-top: 15px;'>منصة MentaCare الذكية</h2>
                        </div>
                        
                        <div style='background-color: #f8fafc; padding: 30px; border-radius: 12px; text-align: center; border: 1px solid #edf2f7;'>
                            <p style='font-size: 16px; color: #4a5568; margin-bottom: 10px;'>طلب إعادة تعيين كلمة المرور</p>
                            <div style='background: #1e3a8a; color: #ffffff; padding: 15px 30px; font-size: 32px; font-weight: bold; border-radius: 8px; display: inline-block; letter-spacing: 5px;'>
                                {code}
                            </div>
                            <p style='font-size: 12px; color: #a0aec0; margin-top: 30px;'>
                                هذا الكود صالح لمدة 10 دقائق فقط.
                            </p>
                        </div>
                        <div style='text-align: center; margin-top: 25px; font-size: 11px; color: #a0aec0;'>
                            &copy; 2026 MentaCare | مشروع تخرج - جامعة EELU
                        </div>
                    </div>";

                await _emailService.SendEmailAsync(email, "MentaCare - رمز استعادة كلمة المرور", htmlMessage);
            }

            return result;
        }

        // باقي الميثودات (VerifyResetCodeAsync و ExecuteResetPasswordAsync) زي ما هي بدون تغيير
        public async Task<bool> VerifyResetCodeAsync(VerifyCodeDto model)
        {
            var tokens = await _unitOfWork.Repository<PasswordResetToken>()
                .FindAsync(t => t.Email == model.Email && t.Code == model.Code && !t.IsUsed);
            var latestToken = tokens.OrderByDescending(t => t.CreatedAt).FirstOrDefault();
            return latestToken != null && latestToken.ExpiresAt > DateTime.UtcNow;
        }

        public async Task<bool> ExecuteResetPasswordAsync(ResetPasswordDto model)
        {
            var tokens = await _unitOfWork.Repository<PasswordResetToken>()
                .FindAsync(t => t.Email == model.Email && t.Code == model.Code && !t.IsUsed);
            var token = tokens.OrderByDescending(t => t.CreatedAt).FirstOrDefault();
            if (token == null || token.ExpiresAt < DateTime.UtcNow) return false;

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            bool isUpdated = false;

            var patients = await _unitOfWork.Repository<Patient>().FindAsync(p => p.Email.ToLower() == model.Email.ToLower());
            var patient = patients.FirstOrDefault();
            if (patient != null) { patient.Password = hashedPassword; _unitOfWork.Repository<Patient>().Update(patient); isUpdated = true; }
            else
            {
                var doctors = await _unitOfWork.Repository<Doctor>().FindAsync(d => d.Email.ToLower() == model.Email.ToLower());
                var doctor = doctors.FirstOrDefault();
                if (doctor != null) { doctor.Password = hashedPassword; _unitOfWork.Repository<Doctor>().Update(doctor); isUpdated = true; }
            }

            if (!isUpdated) return false;
            token.IsUsed = true;
            _unitOfWork.Repository<PasswordResetToken>().Update(token);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using ServiceAbstraction;

namespace Service
{
    public class EmailService : IEmailService
    {
        // حذفنا الـ Constructor والـ env لأننا مش محتاجينهم خلاص
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            using var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("almhndsyhyy232@gmail.com", "ixud ueod pcuo fjvn"),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("almhndsyhyy232@gmail.com", "MentaCare Platform"),
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true
            };
            mailMessage.To.Add(email);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
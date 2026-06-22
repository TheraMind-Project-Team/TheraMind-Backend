using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IEmailService
    {
        // ميثود واحدة بسيطة بتستقبل الإيميل، العنوان، ومحتوى الـ HTML
        Task SendEmailAsync(string email, string subject, string htmlMessage);
    }
}
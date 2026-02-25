using Microsoft.AspNetCore.Identity.UI.Services;
namespace DocumentGenerator1.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // مؤقتاً لا نفعل شيئ
            return Task.CompletedTask;
        }
    }
}
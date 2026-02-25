
using DocumentGenerator1.Models;

namespace DocumentGenerator1.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendDocumentApprovedEmailAsync(string to, int documentId);
        Task SendDocumentRejectedEmailAsync(string to, int documentId, string reason);
        Task SendDocumentEmailAsync(string to, UserDocument document, byte[] pdfContent);
        Task SendReviewReminderEmailAsync(string to, UserDocument document);
    }
}

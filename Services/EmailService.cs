using System.Net;
using System.Net.Mail;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator.Web.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                // تكوين SMTP من appsettings.json
                var smtpServer = _configuration["Email:SmtpServer"] ?? "smtp.gmail.com";
                var smtpPort = int.Parse(_configuration["Email:SmtpPort"] ?? "587");
                var smtpUsername = _configuration["Email:Username"];
                var smtpPassword = _configuration["Email:Password"];
                var fromEmail = _configuration["Email:From"] ?? "noreply@documentgenerator.com";

                using var client = new SmtpClient(smtpServer, smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword)
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail, "Document Generator"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(to);

                await client.SendMailAsync(mailMessage);

                _logger.LogInformation("Email sent to {To}", to);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {To}", to);
                // لا نرمي الخطأ هنا حتى لا يؤثر على العملية الأساسية
            }
        }

        public async Task SendDocumentApprovedEmailAsync(string to, int documentId)
        {
            var subject = "Your document has been approved";
            var body = $@"
                <h2>Document Approved</h2>
                <p>Your document #{documentId} has been approved.</p>
                <p>You can now download it from your dashboard.</p>
                <p><a href='https://yourdomain.com/DownloadDocument/{documentId}'>Click here to download</a></p>
                <br>
                <p>Thank you for using Document Generator!</p>";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendDocumentRejectedEmailAsync(string to, int documentId, string reason)
        {
            var subject = "Your document needs revision";
            var body = $@"
                <h2>Document Requires Revision</h2>
                <p>Your document #{documentId} has been reviewed and needs revision.</p>
                <p><strong>Reason:</strong> {reason}</p>
                <p>Please update your document and resubmit.</p>
                <br>
                <p>Thank you for using Document Generator!</p>";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendDocumentEmailAsync(string to, UserDocument document, byte[] pdfContent)
        {
            try
            {
                using var client = new SmtpClient();
                // تكوين SMTP...

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("noreply@documentgenerator.com", "Document Generator"),
                    Subject = $"Your Document #{document.Id}",
                    Body = $@"
                        <h2>Your Document is Ready</h2>
                        <p>Please find attached your document.</p>
                        <p>Template: {document.Template?.Name}</p>
                        <p>Generated: {document.CreatedAt:yyyy-MM-dd HH:mm}</p>",
                    IsBodyHtml = true
                };
                mailMessage.To.Add(to);

                // إرفاق الـ PDF
                var attachment = new Attachment(new MemoryStream(pdfContent), $"Document_{document.Id}.pdf", "application/pdf");
                mailMessage.Attachments.Add(attachment);

                await client.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending document email to {To}", to);
            }
        }

        public async Task SendReviewReminderEmailAsync(string to, UserDocument document)
        {
            var subject = "Document Review Reminder";
            var body = $@"
                <h2>Document Review Required</h2>
                <p>This is a reminder that document #{document.Id} requires review.</p>
                <p><strong>Document:</strong> {document.Template?.Name}</p>
                <p><strong>Created:</strong> {document.CreatedAt:yyyy-MM-dd}</p>
                <p><strong>Review Date:</strong> {document.ReviewDate:yyyy-MM-dd}</p>
                <p>Please log in to review this document.</p>
                <br>
                <p>Thank you!</p>";

            await SendEmailAsync(to, subject, body);
        }
    }
}
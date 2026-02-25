using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using DocumentGenerator1.Data;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Services
{
    public class ReminderService : IReminderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<ReminderService> _logger;
        private readonly List<ReminderLog> _reminderLogs = new();

        public ReminderService(
            ApplicationDbContext context,
            IEmailService emailService,
            ILogger<ReminderService> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task CheckAndSendReviewRemindersAsync()
        {
            try
            {
                _logger.LogInformation("Starting review reminder check at {Time}", DateTime.UtcNow);

                var documentsNeedingReview = await GetDocumentsNeedingReviewAsync(7); // Next 7 days

                _logger.LogInformation("Found {Count} documents needing review", documentsNeedingReview.Count);

                foreach (var document in documentsNeedingReview)
                {
                    try
                    {
                        await SendDocumentReviewReminderAsync(document);

                        // تحديث حالة المراجعة
                        document.IsReviewed = true;
                        await _context.SaveChangesAsync();

                        _logger.LogInformation("Reminder sent for document {DocumentId}", document.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending reminder for document {DocumentId}", document.Id);

                        _reminderLogs.Add(new ReminderLog
                        {
                            DocumentId = document.Id,
                            UserId = document.UserId,
                            UserEmail = document.User?.Email,
                            SentAt = DateTime.UtcNow,
                            Success = false,
                            ErrorMessage = ex.Message
                        });
                    }
                }

                _logger.LogInformation("Completed review reminder check at {Time}", DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in review reminder check");
                throw;
            }
        }

        public async Task<List<UserDocument>> GetDocumentsNeedingReviewAsync(int daysAhead = 7)
        {
            var reviewDate = DateTime.UtcNow.AddDays(daysAhead);
            var today = DateTime.UtcNow.Date;

            return await _context.UserDocuments
                .Include(d => d.User)
                .Include(d => d.Template)
                .Where(d => d.ReviewDate.HasValue &&
                           d.ReviewDate.Value.Date <= reviewDate.Date &&
                           d.ReviewDate.Value.Date >= today &&
                           !d.IsReviewed)
                .OrderBy(d => d.ReviewDate)
                .ToListAsync();
        }

        public async Task SendDocumentReviewReminderAsync(UserDocument document)
        {
            if (document.User == null || string.IsNullOrEmpty(document.User.Email))
            {
                _logger.LogWarning("Document {DocumentId} has no user email", document.Id);
                return;
            }

            var daysUntilReview = (document.ReviewDate.Value - DateTime.UtcNow).Days;

            var subject = daysUntilReview <= 0
                ? "URGENT: Document Review Overdue"
                : $"Reminder: Document Review in {daysUntilReview} Days";

            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <h2 style='color: {(daysUntilReview <= 0 ? "#dc3545" : "#007bff")};'>
                        Document Review {(daysUntilReview <= 0 ? "Overdue" : "Reminder")}
                    </h2>
                    
                    <div style='background-color: #f8f9fa; padding: 20px; border-radius: 5px;'>
                        <p><strong>Document ID:</strong> #{document.Id}</p>
                        <p><strong>Template:</strong> {document.Template?.Name}</p>
                        <p><strong>Created:</strong> {document.CreatedAt:yyyy-MM-dd}</p>
                        <p><strong>Review Date:</strong> {document.ReviewDate:yyyy-MM-dd}</p>
                        <p><strong>Status:</strong> {document.Status}</p>
                        
                        {(daysUntilReview <= 0 ?
                            "<p style='color: #dc3545;'><strong>⚠️ This document review is overdue.</strong></p>" :
                            "<p>Please review this document at your earliest convenience.</p>")}
                    </div>
                    
                    <div style='margin-top: 20px;'>
                        <a href='https://yourdomain.com/Admin/Documents/Review/{document.Id}' 
                           style='background-color: #007bff; color: white; padding: 10px 20px; 
                                  text-decoration: none; border-radius: 5px; display: inline-block;'>
                            Review Document Now
                        </a>
                    </div>
                    
                    <hr style='margin: 20px 0;' />
                    <p style='color: #6c757d; font-size: 12px;'>
                        This is an automated reminder from Document Generator System.
                        Please do not reply to this email.
                    </p>
                </div>";

            await _emailService.SendEmailAsync(document.User.Email, subject, body);

            _reminderLogs.Add(new ReminderLog
            {
                DocumentId = document.Id,
                UserId = document.UserId,
                UserEmail = document.User.Email,
                SentAt = DateTime.UtcNow,
                Success = true
            });

            // تسجيل العملية
            await AuditService.LogAsync(document.UserId, "Review Reminder",
                $"Sent review reminder for document {document.Id}", _context);
        }

        public async Task ScheduleDocumentReviewAsync(int documentId, DateTime reviewDate)
        {
            var document = await _context.UserDocuments.FindAsync(documentId);
            if (document == null)
                throw new Exception("Document not found");

            document.ReviewDate = reviewDate;
            document.IsReviewed = false;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Scheduled review for document {DocumentId} on {ReviewDate}",
                documentId, reviewDate.ToString("yyyy-MM-dd"));
        }

        public async Task<List<ReminderLog>> GetReminderLogsAsync(DateTime fromDate, DateTime toDate)
        {
            // في التطبيق الحقيقي، كان المفروض نخزن الـ Logs في قاعدة البيانات
            // لكن للتبسيط، بنرجع الـ Logs من الذاكرة
            return _reminderLogs
                .Where(l => l.SentAt >= fromDate && l.SentAt <= toDate)
                .OrderByDescending(l => l.SentAt)
                .ToList();
        }
    }
}

using DocumentGenerator1.Models;

namespace DocumentGenerator1.Services
{
    public interface IReminderService
    {
        Task CheckAndSendReviewRemindersAsync();
        Task<List<UserDocument>> GetDocumentsNeedingReviewAsync(int daysAhead = 7);
        Task SendDocumentReviewReminderAsync(UserDocument document);
        Task ScheduleDocumentReviewAsync(int documentId, DateTime reviewDate);
        Task<List<ReminderLog>> GetReminderLogsAsync(DateTime fromDate, DateTime toDate);
    }

    public class ReminderLog
    {
        public int Id { get; set; }
        public int DocumentId { get; set; }
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public DateTime SentAt { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }
}

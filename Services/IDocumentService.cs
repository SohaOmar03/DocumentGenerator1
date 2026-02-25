
using DocumentGenerator1.Models;

namespace DocumentGenerator1.Services
{
    public interface IDocumentService
    {
        Task<UserDocument> CreateDocumentAsync(int templateId, string userId, Dictionary<string, string> formData);
        Task<UserDocument> GetDocumentByIdAsync(int id);
        Task<List<UserDocument>> GetUserDocumentsAsync(string userId);
        Task<UserDocument> ApproveDocumentAsync(int id, string adminId);
        Task<UserDocument> RejectDocumentAsync(int id, string adminId, string reason);
        Task<byte[]> DownloadDocumentAsync(int id);
        Task SendDocumentEmailAsync(int id, string email);
        Task<List<UserDocument>> GetDocumentsNeedingReviewAsync(int daysAhead = 7);
    }
}
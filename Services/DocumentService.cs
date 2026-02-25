using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using DocumentGenerator1.Data;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPdfService _pdfService;
        private readonly IEmailService _emailService;
        private readonly ILogger<DocumentService> _logger;

        public DocumentService(
            ApplicationDbContext context,
            IPdfService pdfService,
            IEmailService emailService,
            ILogger<DocumentService> logger)
        {
            _context = context;
            _pdfService = pdfService;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<UserDocument> CreateDocumentAsync(int templateId, string userId, Dictionary<string, string> formData)
        {
            try
            {
                var template = await _context.Templates
                    .FirstOrDefaultAsync(t => t.Id == templateId);

                if (template == null)
                    throw new Exception("Template not found");

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    throw new Exception("User not found");

                // Generate PDF
                var pdfContent = await _pdfService.GenerateDocumentFromTemplateAsync(template, formData, user);
                var pdfPath = _pdfService.SavePdfFile(pdfContent, $"doc_{templateId}_{userId}_{DateTime.Now.Ticks}");

                // Create document record
                var document = new UserDocument
                {
                    UserId = userId,
                    TemplateId = templateId,
                    QuestionnaireResponses = JsonSerializer.Serialize(formData),
                    PdfContent = pdfContent,
                    PdfPath = pdfPath,
                    Status = "Pending", // بحاجة لموافقة المشرف
                    CreatedAt = DateTime.UtcNow,
                    ReviewDate = DateTime.UtcNow.AddDays(template.ReviewPeriodDays),
                    IsReviewed = false
                };

                _context.UserDocuments.Add(document);
                await _context.SaveChangesAsync();

                // Log the action
                await AuditService.LogAsync(userId, "Create Document", $"Created document for template: {template.Name}", _context);

                return document;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating document");
                throw;
            }
        }

        public async Task<UserDocument> GetDocumentByIdAsync(int id)
        {
            return await _context.UserDocuments
                .Include(d => d.User)
                .Include(d => d.Template)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<UserDocument>> GetUserDocumentsAsync(string userId)
        {
            return await _context.UserDocuments
                .Include(d => d.Template)
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }

        public async Task<UserDocument> ApproveDocumentAsync(int id, string adminId)
        {
            var document = await GetDocumentByIdAsync(id);
            if (document == null)
                throw new Exception("Document not found");

            document.Status = "Approved";
            document.ApprovedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Send email to user
            if (document.User != null && !string.IsNullOrEmpty(document.User.Email))
            {
                await _emailService.SendDocumentApprovedEmailAsync(document.User.Email, document.Id);
            }

            await AuditService.LogAsync(adminId, "Approve Document", $"Approved document {id}", _context);

            return document;
        }

        public async Task<UserDocument> RejectDocumentAsync(int id, string adminId, string reason)
        {
            var document = await GetDocumentByIdAsync(id);
            if (document == null)
                throw new Exception("Document not found");

            document.Status = "Rejected";

            await _context.SaveChangesAsync();

            // Send email to user
            if (document.User != null && !string.IsNullOrEmpty(document.User.Email))
            {
                await _emailService.SendDocumentRejectedEmailAsync(document.User.Email, document.Id, reason);
            }

            await AuditService.LogAsync(adminId, "Reject Document", $"Rejected document {id}. Reason: {reason}", _context);

            return document;
        }

        public async Task<byte[]> DownloadDocumentAsync(int id)
        {
            var document = await _context.UserDocuments
                .FirstOrDefaultAsync(d => d.Id == id);

            if (document == null)
                throw new Exception("Document not found");

            if (document.Status != "Approved")
                throw new Exception("Document not approved yet");

            return document.PdfContent;
        }

        public async Task SendDocumentEmailAsync(int id, string email)
        {
            var document = await GetDocumentByIdAsync(id);
            if (document == null)
                throw new Exception("Document not found");

            var pdfContent = await DownloadDocumentAsync(id);
            await _emailService.SendDocumentEmailAsync(email, document, pdfContent);
        }

        public async Task<List<UserDocument>> GetDocumentsNeedingReviewAsync(int daysAhead = 7)
        {
            var reviewDate = DateTime.UtcNow.AddDays(daysAhead);

            return await _context.UserDocuments
                .Include(d => d.User)
                .Include(d => d.Template)
                .Where(d => d.ReviewDate <= reviewDate && !d.IsReviewed)
                .ToListAsync();
        }
    }
}

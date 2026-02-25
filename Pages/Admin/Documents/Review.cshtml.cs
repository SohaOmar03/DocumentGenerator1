using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Pages.Admin.Documents
{
    [Authorize(Roles = "Admin")]
    public class ReviewModel : PageModel
    {
        private readonly IDocumentService _documentService;
        private readonly IReminderService _reminderService;
        private readonly ILogger<ReviewModel> _logger;

        public ReviewModel(
            IDocumentService documentService,
            IReminderService reminderService,
            ILogger<ReviewModel> logger)
        {
            _documentService = documentService;
            _reminderService = reminderService;
            _logger = logger;
        }

        public UserDocument Document { get; set; }
        public Dictionary<string, string> FormData { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Document = await _documentService.GetDocumentByIdAsync(id);

            if (Document == null)
            {
                return NotFound();
            }

            // Load form data
            if (!string.IsNullOrEmpty(Document.QuestionnaireResponses))
            {
                FormData = JsonSerializer.Deserialize<Dictionary<string, string>>(Document.QuestionnaireResponses);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostApproveAsync(int id, DateTime reviewDate)
        {
            try
            {
                var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                // Approve document
                var document = await _documentService.ApproveDocumentAsync(id, adminId);

                // Schedule next review
                await _reminderService.ScheduleDocumentReviewAsync(id, reviewDate);

                TempData["Success"] = "Document approved successfully!";

                _logger.LogInformation("Document {DocumentId} approved by admin {AdminId}", id, adminId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving document {DocumentId}", id);
                TempData["Error"] = "Error approving document.";
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostRejectAsync(int id, string reason)
        {
            try
            {
                var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                // Reject document
                var document = await _documentService.RejectDocumentAsync(id, adminId, reason);

                TempData["Success"] = "Document rejected successfully!";

                _logger.LogInformation("Document {DocumentId} rejected by admin {AdminId}", id, adminId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting document {DocumentId}", id);
                TempData["Error"] = "Error rejecting document.";
            }

            return RedirectToPage(new { id });
        }
    }
}
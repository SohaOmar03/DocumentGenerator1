using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Pages
{
    [Authorize]
    public class DocumentDetailsModel : PageModel
    {
        private readonly IDocumentService _documentService;
        private readonly ILogger<DocumentDetailsModel> _logger;

        public DocumentDetailsModel(IDocumentService documentService, ILogger<DocumentDetailsModel> logger)
        {
            _documentService = documentService;
            _logger = logger;
        }

        public UserDocument Document { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                Document = await _documentService.GetDocumentByIdAsync(id);

                if (Document == null)
                {
                    TempData["Error"] = "Document not found.";
                    return RedirectToPage("/MyDocuments");
                }

                //  √ﬂœ √‰ «·„” Œœ„ Ì„·ﬂ Â–« «·„” ‰œ √Ê ÂÊ Admin
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (Document.UserId != userId && !User.IsInRole("Admin"))
                {
                    return Forbid();
                }

                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading document {DocumentId}", id);
                TempData["Error"] = "Error loading document details.";
                return RedirectToPage("/MyDocuments");
            }
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Pages
{
    [Authorize]
    public class DownloadDocumentModel : PageModel
    {
        private readonly IDocumentService _documentService;
        private readonly ILogger<DownloadDocumentModel> _logger;

        public DownloadDocumentModel(IDocumentService documentService, ILogger<DownloadDocumentModel> logger)
        {
            _documentService = documentService;
            _logger = logger;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                var document = await _documentService.GetDocumentByIdAsync(id);

                //  √ﬂœ √‰ «·„” Œœ„ Ì„·ﬂ Â–« «·„” ‰œ
                if (document.UserId != User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
                {
                    return Forbid();
                }

                if (document.Status != "Approved")
                {
                    TempData["Error"] = "Document is not approved yet.";
                    return RedirectToPage("/MyDocuments");
                }

                var pdfContent = await _documentService.DownloadDocumentAsync(id);

                return File(pdfContent, "application/pdf", $"Document_{id}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading document {DocumentId}", id);
                TempData["Error"] = "Error downloading document.";
                return RedirectToPage("/MyDocuments");
            }
        }
    }
}

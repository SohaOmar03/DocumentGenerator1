using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Pages
{
    [Authorize]
    public class MyDocumentsModel : PageModel
    {
        private readonly IDocumentService _documentService;
        private readonly ILogger<MyDocumentsModel> _logger;

        public MyDocumentsModel(IDocumentService documentService, ILogger<MyDocumentsModel> logger)
        {
            _documentService = documentService;
            _logger = logger;
        }

        public List<UserDocument> Documents { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                Documents = await _documentService.GetUserDocumentsAsync(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user documents");
                TempData["Error"] = "Error loading your documents.";
            }
        }
    }
}

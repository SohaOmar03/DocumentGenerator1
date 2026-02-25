using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Pages.Admin.Templates
{
    [Authorize(Roles = "Admin")]
    public class DuplicateModel : PageModel
    {
        private readonly ITemplateService _templateService;
        private readonly ILogger<DuplicateModel> _logger;

        public DuplicateModel(ITemplateService templateService, ILogger<DuplicateModel> logger)
        {
            _templateService = templateService;
            _logger = logger;
        }

        public Template OriginalTemplate { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            OriginalTemplate = await _templateService.GetTemplateByIdAsync(id);

            if (OriginalTemplate == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var newTemplate = await _templateService.DuplicateTemplateAsync(id, userId);

                if (newTemplate != null)
                {
                    TempData["Success"] = "Template duplicated successfully!";
                    return RedirectToPage("./Edit", new { id = newTemplate.Id });
                }
                else
                {
                    TempData["Error"] = "Failed to duplicate template.";
                    return RedirectToPage("./Index");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error duplicating template {TemplateId}", id);
                TempData["Error"] = "An error occurred while duplicating the template.";
                return RedirectToPage("./Index");
            }
        }
    }
}

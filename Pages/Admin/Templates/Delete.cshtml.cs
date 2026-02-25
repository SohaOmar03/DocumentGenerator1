using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Pages.Admin.Templates
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly ITemplateService _templateService;
        private readonly ILogger<DeleteModel> _logger;

        public DeleteModel(ITemplateService templateService, ILogger<DeleteModel> logger)
        {
            _templateService = templateService;
            _logger = logger;
        }

        [BindProperty]
        public Template Template { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Template = await _templateService.GetTemplateByIdAsync(id);

            if (Template == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                var result = await _templateService.DeleteTemplateAsync(id);

                if (result)
                {
                    TempData["Success"] = "Template deleted successfully!";
                    return RedirectToPage("./Index");
                }
                else
                {
                    TempData["Error"] = "Template not found.";
                    return RedirectToPage("./Index");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting template {TemplateId}", id);
                TempData["Error"] = "An error occurred while deleting the template.";
                return RedirectToPage("./Index");
            }
        }
    }
}

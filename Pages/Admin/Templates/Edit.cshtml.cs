using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;
using DocumentGenerator1.Models.ViewModels;

namespace DocumentGenerator1.Pages.Admin.Templates
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ITemplateService _templateService;
        private readonly ILogger<EditModel> _logger;

        public EditModel(ITemplateService templateService, ILogger<EditModel> logger)
        {
            _templateService = templateService;
            _logger = logger;
        }

        [BindProperty]
        public TemplateViewModel Input { get; set; }

        public Template Template { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var template = await _templateService.GetTemplateByIdAsync(id);
            if (template == null)
            {
                return NotFound();
            }

            Template = template;
            Input = new TemplateViewModel
            {
                Id = template.Id,
                Name = template.Name,
                Description = template.Description,
                Price = template.Price,
                IsActive = template.IsActive,
                ReviewPeriodDays = template.ReviewPeriodDays,
                QuestionnaireJson = template.QuestionnaireJson
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                await _templateService.UpdateTemplateAsync(Input);
                TempData["Success"] = "Template updated successfully!";
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating template");
                ModelState.AddModelError(string.Empty, "An error occurred while updating the template.");
                return Page();
            }
        }
    }
}
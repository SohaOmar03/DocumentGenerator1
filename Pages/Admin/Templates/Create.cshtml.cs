using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;
using DocumentGenerator1.Models.ViewModels;
using System.Text.Json;

namespace DocumentGenerator1.Pages.Admin.Templates
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ITemplateService _templateService;
        private readonly ILogger<CreateModel> _logger;

        public CreateModel(ITemplateService templateService, ILogger<CreateModel> logger)
        {
            _templateService = templateService;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        [BindProperty]
        public List<TemplateFieldInput> Fields { get; set; } = new();

        public class InputModel
        {
            [Required]
            [Display(Name = "Template Name")]
            public string Name { get; set; }

            [Display(Name = "Description")]
            public string Description { get; set; }

            [Required]
            [Display(Name = "Price")]
            [DataType(DataType.Currency)]
            public decimal Price { get; set; }

            [Display(Name = "Review Period (Days)")]
            public int ReviewPeriodDays { get; set; } = 30;

            [Display(Name = "Is Active")]
            public bool IsActive { get; set; } = true;

            [Display(Name = "Template File")]
            public IFormFile TemplateFile { get; set; }
        }

        public class TemplateFieldInput
        {
            public string FieldName { get; set; }
            public string FieldType { get; set; }
            public string FieldOptions { get; set; }
            public bool IsRequired { get; set; }
        }

        public void OnGet()
        {
            //  ÂÌ∆… «·’›Õ…
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                //  ÃÂÌ“ «·‹ Questionnaire JSON „‰ «·ÕﬁÊ·
                var questionnaire = new
                {
                    fields = Fields?.Select(f => new
                    {
                        name = f.FieldName,
                        type = f.FieldType,
                        required = f.IsRequired,
                        options = !string.IsNullOrEmpty(f.FieldOptions)
                            ? f.FieldOptions.Split(',').Select(o => o.Trim()).ToArray()
                            : null
                    }).ToArray()
                };

                var templateViewModel = new TemplateViewModel
                {
                    Name = Input.Name,
                    Description = Input.Description,
                    Price = Input.Price,
                    IsActive = Input.IsActive,
                    ReviewPeriodDays = Input.ReviewPeriodDays,
                    TemplateFile = Input.TemplateFile,
                    QuestionnaireJson = JsonSerializer.Serialize(questionnaire)
                };

                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                var template = await _templateService.CreateTemplateAsync(templateViewModel, userId);

                TempData["Success"] = "Template created successfully!";
                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating template");
                ModelState.AddModelError(string.Empty, "An error occurred while creating the template.");
                return Page();
            }
        }
    }
}

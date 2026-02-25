using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using DocumentGenerator1.Models.ViewModels;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Pages
{
    [Authorize(Roles = "EndUser,Distributor,Admin")]
    public class GenerateModel : PageModel
    {
        private readonly ITemplateService _templateService;
        private readonly IDocumentService _documentService;
        private readonly ILogger<GenerateModel> _logger;

        public GenerateModel(
            ITemplateService templateService,
            IDocumentService documentService,
            ILogger<GenerateModel> logger)
        {
            _templateService = templateService;
            _documentService = documentService;
            _logger = logger;
        }

        public Template Template { get; set; }
        public QuestionnaireViewModel Questionnaire { get; set; }

        [BindProperty]
        public Dictionary<string, string> FormData { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Template = await _templateService.GetTemplateByIdAsync(id);

            if (Template == null)
            {
                return NotFound();
            }

            //  √ﬂœ √‰ «·ﬁ«·» ‰‘ÿ
            if (!Template.IsActive)
            {
                TempData["Error"] = "This template is currently not available.";
                return RedirectToPage("/Dashboard");
            }

            Questionnaire = await _templateService.GetQuestionnaireForTemplateAsync(id);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                // «· Õﬁﬁ „‰ «·»Ì«‰«  «·„ÿ·Ê»…
                var template = await _templateService.GetTemplateByIdAsync(id);
                var questionnaire = await _templateService.GetQuestionnaireForTemplateAsync(id);

                if (questionnaire?.Fields != null)
                {
                    foreach (var field in questionnaire.Fields.Where(f => f.IsRequired))
                    {
                        if (!FormData.ContainsKey(field.FieldName) || string.IsNullOrWhiteSpace(FormData[field.FieldName]))
                        {
                            ModelState.AddModelError(string.Empty, $"The field '{field.FieldName}' is required.");
                        }
                    }
                }

                if (!ModelState.IsValid)
                {
                    Template = template;
                    Questionnaire = questionnaire;
                    return Page();
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                // ≈‰‘«¡ «·„” ‰œ
                var document = await _documentService.CreateDocumentAsync(id, userId, FormData);

                TempData["Success"] = "Document generated successfully! It will be reviewed by our team.";

                // ≈–« ﬂ«‰ «·„” Œœ„ Admin √Ê Distributor° Ì„ﬂ‰Â «·„Ê«›ﬁ… „»«‘—…
                if (User.IsInRole("Admin"))
                {
                    return RedirectToPage("/Admin/Documents/Review", new { id = document.Id });
                }

                return RedirectToPage("/MyDocuments");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating document for template {TemplateId}", id);
                TempData["Error"] = "An error occurred while generating the document.";

                // ≈⁄«œ…  Õ„Ì· «·»Ì«‰« 
                Template = await _templateService.GetTemplateByIdAsync(id);
                Questionnaire = await _templateService.GetQuestionnaireForTemplateAsync(id);

                return Page();
            }
        }
    }
}

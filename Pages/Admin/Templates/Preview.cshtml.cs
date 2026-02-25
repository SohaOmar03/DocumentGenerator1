using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DocumentGenerator1.Models.ViewModels;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;
using System.Text.Json;

namespace DocumentGenerator1.Pages.Admin.Templates
{
    [Authorize(Roles = "Admin")]
    public class PreviewModel : PageModel
    {
        private readonly ITemplateService _templateService;

        public PreviewModel(ITemplateService templateService)
        {
            _templateService = templateService;
        }

        public Template Template { get; set; }
        public QuestionnaireViewModel Questionnaire { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Template = await _templateService.GetTemplateByIdAsync(id);

            if (Template == null)
            {
                return NotFound();
            }

            Questionnaire = await _templateService.GetQuestionnaireForTemplateAsync(id);

            return Page();
        }
    }
}

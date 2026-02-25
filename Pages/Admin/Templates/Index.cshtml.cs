using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DocumentGenerator1.Models;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Pages.Admin.Templates
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ITemplateService _templateService;

        public IndexModel(ITemplateService templateService)
        {
            _templateService = templateService;
        }

        public List<Template> Templates { get; set; }

        public async Task OnGetAsync()
        {
            Templates = await _templateService.GetAllTemplatesAsync();
        }
    }
}

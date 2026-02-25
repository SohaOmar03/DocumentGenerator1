using DocumentGenerator1.Models;
using DocumentGenerator1.Models.ViewModels;

namespace DocumentGenerator1.Services
{
    public interface ITemplateService
    {
        Task<List<Template>> GetAllTemplatesAsync();
        Task<List<Template>> GetActiveTemplatesAsync();
        Task<Template> GetTemplateByIdAsync(int id);
        Task<Template> CreateTemplateAsync(TemplateViewModel model, string userId);
        Task<Template> UpdateTemplateAsync(TemplateViewModel model);
        Task<bool> DeleteTemplateAsync(int id);
        Task<QuestionnaireViewModel> GetQuestionnaireForTemplateAsync(int templateId);
        Task<Template> DuplicateTemplateAsync(int id, string userId);
    }
}

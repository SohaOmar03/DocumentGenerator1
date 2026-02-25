using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using DocumentGenerator1.Data;
using DocumentGenerator1.Models;
using DocumentGenerator1.Models.ViewModels;
using DocumentGenerator1.Services;

namespace DocumentGenerator.Web.Services
{
    public class TemplateService : ITemplateService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<TemplateService> _logger;

        public TemplateService(
            ApplicationDbContext context,
            IWebHostEnvironment webHostEnvironment,
            ILogger<TemplateService> logger)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        public async Task<List<Template>> GetAllTemplatesAsync()
        {
            return await _context.Templates
                .Include(t => t.Fields)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Template>> GetActiveTemplatesAsync()
        {
            return await _context.Templates
                .Where(t => t.IsActive)
                .Include(t => t.Fields)
                .ToListAsync();
        }

        public async Task<Template> GetTemplateByIdAsync(int id)
        {
            return await _context.Templates
                .Include(t => t.Fields)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Template> CreateTemplateAsync(TemplateViewModel model, string userId)
        {
            try
            {
                // حفظ ملف القالب إذا وجد
                string templatePath = null;
                if (model.TemplateFile != null && model.TemplateFile.Length > 0)
                {
                    templatePath = await SaveTemplateFile(model.TemplateFile);
                }

                var template = new Template
                {
                    Name = model.Name,
                    Description = model.Description,
                    Price = model.Price,
                    TemplatePath = templatePath,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    ReviewPeriodDays = model.ReviewPeriodDays,
                    QuestionnaireJson = model.QuestionnaireJson ?? "{}"
                };

                _context.Templates.Add(template);
                await _context.SaveChangesAsync();

                // تسجيل العملية
                await AuditService.LogAsync(userId, "Create Template", $"Created template: {template.Name}", _context);

                return template;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating template");
                throw;
            }
        }

        public async Task<Template> UpdateTemplateAsync(TemplateViewModel model)
        {
            var template = await _context.Templates.FindAsync(model.Id);
            if (template == null)
                throw new Exception("Template not found");

            template.Name = model.Name;
            template.Description = model.Description;
            template.Price = model.Price;
            template.IsActive = model.IsActive;
            template.ReviewPeriodDays = model.ReviewPeriodDays;
            template.UpdatedAt = DateTime.UtcNow;

            if (model.TemplateFile != null && model.TemplateFile.Length > 0)
            {
                // حذف الملف القديم إذا وجد
                if (!string.IsNullOrEmpty(template.TemplatePath))
                {
                    DeleteTemplateFile(template.TemplatePath);
                }
                template.TemplatePath = await SaveTemplateFile(model.TemplateFile);
            }

            await _context.SaveChangesAsync();
            return template;
        }

        public async Task<bool> DeleteTemplateAsync(int id)
        {
            var template = await _context.Templates.FindAsync(id);
            if (template == null)
                return false;

            // حذف الملف المرتبط
            if (!string.IsNullOrEmpty(template.TemplatePath))
            {
                DeleteTemplateFile(template.TemplatePath);
            }

            _context.Templates.Remove(template);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<QuestionnaireViewModel> GetQuestionnaireForTemplateAsync(int templateId)
        {
            var template = await GetTemplateByIdAsync(templateId);
            if (template == null)
                return null;

            var fields = new List<TemplateFieldViewModel>();

            // إذا كان في QuestionnaireJson، نحوله إلى Fields
            if (!string.IsNullOrEmpty(template.QuestionnaireJson))
            {
                try
                {
                    var jsonDoc = JsonDocument.Parse(template.QuestionnaireJson);
                    if (jsonDoc.RootElement.TryGetProperty("fields", out var fieldsElement))
                    {
                        foreach (var field in fieldsElement.EnumerateArray())
                        {
                            var fieldVm = new TemplateFieldViewModel
                            {
                                FieldName = field.GetProperty("name").GetString(),
                                FieldType = field.GetProperty("type").GetString(),
                                IsRequired = field.TryGetProperty("required", out var req) ? req.GetBoolean() : false
                            };

                            if (field.TryGetProperty("options", out var options))
                            {
                                fieldVm.FieldOptions = options.EnumerateArray()
                                    .Select(o => o.GetString())
                                    .ToList();
                            }

                            fields.Add(fieldVm);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error parsing questionnaire JSON");
                }
            }

            return new QuestionnaireViewModel
            {
                TemplateId = template.Id,
                TemplateName = template.Name,
                Fields = fields,
                Responses = new Dictionary<string, string>()
            };
        }

        public async Task<Template> DuplicateTemplateAsync(int id, string userId)
        {
            var original = await GetTemplateByIdAsync(id);
            if (original == null)
                return null;

            var newTemplate = new Template
            {
                Name = $"{original.Name} (Copy)",
                Description = original.Description,
                Price = original.Price,
                TemplatePath = original.TemplatePath, // نستخدم نفس الملف
                IsActive = false, // غير نشط افتراضياً
                CreatedAt = DateTime.UtcNow,
                ReviewPeriodDays = original.ReviewPeriodDays,
                QuestionnaireJson = original.QuestionnaireJson
            };

            _context.Templates.Add(newTemplate);
            await _context.SaveChangesAsync();

            await AuditService.LogAsync(userId, "Duplicate Template", $"Duplicated template: {original.Name} to {newTemplate.Name}", _context);

            return newTemplate;
        }

        private async Task<string> SaveTemplateFile(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "templates");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return "/templates/" + uniqueFileName;
        }

        private void DeleteTemplateFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return;

            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, filePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
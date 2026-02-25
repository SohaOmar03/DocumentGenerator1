using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator1.Models.ViewModels
{
    public class TemplateViewModel
    {
        public int Id { get; set; }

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

        public string QuestionnaireJson { get; set; }
    }

    public class TemplateFieldViewModel
    {
        public int Id { get; set; }
        public string FieldName { get; set; }
        public string FieldType { get; set; }
        public List<string> FieldOptions { get; set; }
        public bool IsRequired { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class QuestionnaireViewModel
    {
        public int TemplateId { get; set; }
        public string TemplateName { get; set; }
        public List<TemplateFieldViewModel> Fields { get; set; }
        public Dictionary<string, string> Responses { get; set; }
    }
}
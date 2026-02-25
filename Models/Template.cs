using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator1.Models
{
    public class Template
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string TemplatePath { get; set; }
        public string QuestionnaireJson { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public int ReviewPeriodDays { get; set; } = 30;

        // Navigation properties
        public virtual ICollection<TemplateField> Fields { get; set; }
        public virtual ICollection<UserDocument> Documents { get; set; }
    }
}

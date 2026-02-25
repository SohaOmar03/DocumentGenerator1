using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator1.Models
{
    public class TemplateField
    {
        public int Id { get; set; }

        [Required]
        public int TemplateId { get; set; }

        [Required]
        [StringLength(100)]
        public string FieldName { get; set; }

        [Required]
        [StringLength(50)]
        public string FieldType { get; set; } // text, number, date, dropdown, checkbox, radio

        public string FieldOptions { get; set; } // JSON array for dropdown/radio options
        public bool IsRequired { get; set; }
        public string DataSource { get; set; } // SQL query or table name for dynamic data
        public int DisplayOrder { get; set; }

        // Navigation property
        public virtual Template Template { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator1.Models
{
    public class UserDocument
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public int TemplateId { get; set; }

        public string QuestionnaireResponses { get; set; } // JSON
        public string PdfPath { get; set; }
        public byte[] PdfContent { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ApprovedAt { get; set; }
        public DateTime? ReviewDate { get; set; }
        public bool IsReviewed { get; set; } = false;

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Template Template { get; set; }
        public virtual Payment Payment { get; set; }
    }
}

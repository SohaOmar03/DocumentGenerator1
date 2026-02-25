using System;
using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator1.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string Action { get; set; }

        public string Details { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual ApplicationUser User { get; set; }
    }
}

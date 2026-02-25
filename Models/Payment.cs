using System;
using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator1.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int? DocumentId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [StringLength(100)]
        public string StripePaymentId { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Paid, Failed, Refunded

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual UserDocument Document { get; set; }
    }
}

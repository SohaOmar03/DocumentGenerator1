using System;
using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator1.Models
{
    public class DistributorReward
    {
        public int Id { get; set; }

        [Required]
        public string? DistributorId { get; set; }

        public DateTime Period { get; set; }
        public int EndUsersCount { get; set; }
        public decimal RewardAmount { get; set; }
        public bool IsPaid { get; set; } = false;
        public DateTime? PaidAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual ApplicationUser Distributor { get; set; }
    }
}

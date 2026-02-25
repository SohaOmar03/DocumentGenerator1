using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace DocumentGenerator1.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        // للموزع - معرف المستخدمين الذين أضافهم
        public string? DistributorId { get; set; }
        public virtual ApplicationUser? Distributor { get; set; }

        // المستخدمين النهائيين لهذا الموزع
        public virtual ICollection<ApplicationUser>? EndUsers { get; set; }
    }
}

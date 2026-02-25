using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DocumentGenerator1.Models;

namespace DocumentGenerator1.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Template> Templates { get; set; }
        public DbSet<TemplateField> TemplateFields { get; set; }
        public DbSet<UserDocument> UserDocuments { get; set; }
        public DbSet<DistributorReward> DistributorRewards { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // علاقة المستخدم مع الموزع
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Distributor)
                .WithMany()
                .HasForeignKey(u => u.DistributorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

using DocumentGenerator1.Data;
using DocumentGenerator1.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator1.Services
{
    public static class AuditService
    {
        public static async Task LogAsync(string userId, string action, string details, ApplicationDbContext context)
        {
            var auditLog = new AuditLog
            {
                UserId = userId,
                Action = action,
                Details = details,
                CreatedAt = DateTime.UtcNow
            };

            context.AuditLogs.Add(auditLog);
            await context.SaveChangesAsync();
        }
    }
}

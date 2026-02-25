using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using DocumentGenerator1.Models;
using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator1.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            // إضافة قالب تجريبي
            if (!await context.Templates.AnyAsync())
            {
                var template = new Template
                {
                    Name = "Contract Template",
                    Description = "Standard service contract template",
                    Price = 49.99m,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ReviewPeriodDays = 30,
                    TemplatePath = "templates/default.docx",
                    QuestionnaireJson = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        fields = new Object[]
                        {
                            new { name = "Client Name", type = "text", required = true },
                            new { name = "Contract Date", type = "date", required = true },
                            new { name = "Service Type", type = "dropdown", options = new[] { "Consulting", "Development", "Design" }, required = true }
                        }
                    })
                };

                context.Templates.Add(template);
                await context.SaveChangesAsync();
            }
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using DocumentGenerator1.Data;
using DocumentGenerator1.Models;

namespace DocumentGenerator1.Pages
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuthorizationService _authorizationService;

        public DashboardModel(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IAuthorizationService authorizationService)
        {
            _context = context;
            _userManager = userManager;
            _authorizationService = authorizationService;
        }

        // Admin stats
        public int TotalUsers { get; set; }
        public int TotalDocuments { get; set; }
        public int TotalTemplates { get; set; }
        public decimal TotalRevenue { get; set; }

        // Distributor stats
        public int MyEndUsersCount { get; set; }
        public decimal MyRewards { get; set; }

        // End User stats
        public List<UserDocument> MyDocuments { get; set; }

        // Common
        public List<Template> Templates { get; set; }

        public async Task OnGetAsync()
        {
            var currentUser = await _userManager.GetUserAsync(User);

            // Load templates
            Templates = await _context.Templates
                .Where(t => t.IsActive)
                .ToListAsync();

            if (User.IsInRole(ApplicationRoles.Admin))
            {
                TotalUsers = await _context.Users.CountAsync();
                TotalDocuments = await _context.UserDocuments.CountAsync();
                TotalTemplates = await _context.Templates.CountAsync();
                TotalRevenue = await _context.Payments
                    .Where(p => p.Status == "Paid")
                    .SumAsync(p => p.Amount);
            }

            if (User.IsInRole(ApplicationRoles.Distributor))
            {
                MyEndUsersCount = await _context.Users
                    .Where(u => u.DistributorId == currentUser.Id)
                    .CountAsync();

                MyRewards = await _context.DistributorRewards
                    .Where(r => r.DistributorId == currentUser.Id && !r.IsPaid)
                    .SumAsync(r => r.RewardAmount);
            }

            if (User.IsInRole(ApplicationRoles.EndUser))
            {
                MyDocuments = await _context.UserDocuments
                    .Include(d => d.Template)
                    .Where(d => d.UserId == currentUser.Id)
                    .OrderByDescending(d => d.CreatedAt)
                    .Take(10)
                    .ToListAsync();
            }
        }
    }
}

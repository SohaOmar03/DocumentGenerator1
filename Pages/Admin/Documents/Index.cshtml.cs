using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DocumentGenerator1.Data;
using DocumentGenerator1.Models;

namespace DocumentGenerator1.Pages.Admin.Documents
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ApplicationDbContext context, ILogger<IndexModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public List<UserDocument> Documents { get; set; } = new();

        public int TotalDocuments { get; set; }
        public int PendingDocuments { get; set; }
        public int ApprovedDocuments { get; set; }
        public int OverdueReviews { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Status { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? FromDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? ToDate { get; set; }

        public List<SelectListItem> StatusList { get; } = new()
        {
            new SelectListItem { Value = "Pending", Text = "Pending" },
            new SelectListItem { Value = "Approved", Text = "Approved" },
            new SelectListItem { Value = "Rejected", Text = "Rejected" }
        };

        public async Task OnGetAsync()
        {
            await LoadStatisticsAsync();
            await LoadDocumentsAsync();
        }

        private async Task LoadStatisticsAsync()
        {
            TotalDocuments = await _context.UserDocuments.CountAsync();
            PendingDocuments = await _context.UserDocuments.CountAsync(d => d.Status == "Pending");
            ApprovedDocuments = await _context.UserDocuments.CountAsync(d => d.Status == "Approved");

            OverdueReviews = await _context.UserDocuments
                .CountAsync(d => d.ReviewDate < DateTime.Now && !d.IsReviewed);
        }

        private async Task LoadDocumentsAsync()
        {
            var query = _context.UserDocuments
                .Include(d => d.User)
                .Include(d => d.Template)
                .AsQueryable();

            // Filter by status
            if (!string.IsNullOrEmpty(Status))
            {
                query = query.Where(d => d.Status == Status);
            }

            // Filter by date range
            if (FromDate.HasValue)
            {
                query = query.Where(d => d.CreatedAt.Date >= FromDate.Value.Date);
            }
            if (ToDate.HasValue)
            {
                query = query.Where(d => d.CreatedAt.Date <= ToDate.Value.Date);
            }

            Documents = await query
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DocumentGenerator1.Services;

namespace DocumentGenerator1.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ReminderLogsModel : PageModel
    {
        private readonly IReminderService _reminderService;
        private readonly ILogger<ReminderLogsModel> _logger;

        public ReminderLogsModel(IReminderService reminderService, ILogger<ReminderLogsModel> logger)
        {
            _reminderService = reminderService;
            _logger = logger;
        }

        public List<ReminderLog> Logs { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public DateTime FromDate { get; set; } = DateTime.Now.AddMonths(-1);

        [BindProperty(SupportsGet = true)]
        public DateTime ToDate { get; set; } = DateTime.Now;

        public async Task OnGetAsync()
        {
            try
            {
                Logs = await _reminderService.GetReminderLogsAsync(FromDate, ToDate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading reminder logs");
                TempData["Error"] = "Error loading reminder logs.";
            }
        }
    }
}

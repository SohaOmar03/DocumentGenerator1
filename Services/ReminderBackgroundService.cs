using DocumentGenerator1.Services;

namespace DocumentGenerator1.Services
{
    public class ReminderBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<ReminderBackgroundService> _logger;

        public ReminderBackgroundService(
            IServiceProvider services,
            ILogger<ReminderBackgroundService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Reminder Background Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Check every day at 8 AM
                    var now = DateTime.Now;
                    var nextRun = now.Date.AddHours(8);

                    if (now > nextRun)
                    {
                        nextRun = nextRun.AddDays(1);
                    }

                    var delay = nextRun - now;
                    _logger.LogInformation("Next reminder check scheduled at {NextRun}", nextRun);

                    await Task.Delay(delay, stoppingToken);

                    if (!stoppingToken.IsCancellationRequested)
                    {
                        await CheckAndSendRemindersAsync();
                    }
                }
                catch (TaskCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in reminder background service");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }

            _logger.LogInformation("Reminder Background Service stopped.");
        }

        private async Task CheckAndSendRemindersAsync()
        {
            using var scope = _services.CreateScope();
            var reminderService = scope.ServiceProvider.GetRequiredService<IReminderService>();

            try
            {
                _logger.LogInformation("Starting scheduled reminder check at {Time}", DateTime.Now);
                await reminderService.CheckAndSendReviewRemindersAsync();
                _logger.LogInformation("Completed scheduled reminder check at {Time}", DateTime.Now);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in scheduled reminder check");
            }
        }
    }
}

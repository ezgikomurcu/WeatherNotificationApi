namespace WeatherNotificationApi.Services
{
    public class NotificationScheduler : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public NotificationScheduler(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now.TimeOfDay;

                using (var scope = _scopeFactory.CreateScope())
                {
                    var notificationService = scope.ServiceProvider.GetRequiredService<NotificationProcessingService>();
                    await notificationService.MatchesScheduledTimeAsync(now);
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // her dakika çalışır
            }
        }
    }
}
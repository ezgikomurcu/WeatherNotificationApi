using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text;
using WeatherNotificationApi.DTOs;
using WeatherNotificationApi.Models;

namespace WeatherNotificationApi.Services
{
    public class NotificationProcessingService
    {
        private readonly WeatherNotifierDbContext _context;
        private readonly WeatherApiClient _weatherApiClient;
        private readonly SendMailApiClient _sendMailApiClient;
        private readonly ILogger<NotificationProcessingService> _logger;
        private readonly List<int> RainCodes = [1063, 1180, 1183, 1186, 1189, 1192, 1195, 1240, 1243, 1246, 1273, 1276];

        public NotificationProcessingService(
            WeatherNotifierDbContext context,
            WeatherApiClient weatherApiClient,
            SendMailApiClient sendMailApiClient,
            ILogger<NotificationProcessingService> logger)
        {
            _context = context;
            _weatherApiClient = weatherApiClient;
            _sendMailApiClient = sendMailApiClient;
            _logger = logger;
        }

        public async Task MatchesScheduledTimeAsync(TimeSpan now)
        {
            var notifications = await _context.NotificationOptions
                .Include(n => n.User)
                .Where(n => n.NotificationTime.HasValue &&
                            n.NotificationTime.Value.Hours == now.Hours &&
                            n.NotificationTime.Value.Minutes == now.Minutes
                            )
                .ToListAsync();

            await ShouldSendNotificationAsync(notifications);
        }

        public async Task ShouldSendNotificationAsync(List<NotificationOption> notifications)
        {
            foreach (var notification in notifications)
            {
                var weatherResponse = await _weatherApiClient.GetWeatherAsync(notification);

                if (weatherResponse == null)
                {
                    _logger.LogInformation("ShouldSendNotificationAsync Response: {controlData} ", weatherResponse);

                    continue;
                }

                var shouldSend = false;

                if (notification.DailyNotification == true)
                {
                    shouldSend = true;
                }
                else if (notification.IsRainPreferred == true &&
                         RainCodes.Contains(weatherResponse.ConditionCode))
                {
                    shouldSend = true;
                }
                else if (notification.TempGreaterThan.HasValue &&
                         notification.TempGreaterThan.Value <= weatherResponse.TemperatureC)
                {
                    shouldSend = true;
                }
                else if (notification.TempLessThan.HasValue &&
                         notification.TempLessThan.Value >= weatherResponse.TemperatureC)
                {
                    shouldSend = true;
                }

                if (shouldSend)
                {
                    await BuildMail(notification, weatherResponse);
                }
            }
        }

        public async Task BuildMail(NotificationOption notification, WeatherRequest weatherRequest)
        {
            if (notification.User == null)
            {
                _logger.LogInformation("BuildMail User: {controlData} ", notification.User);
                return;
            }

            var today = DateTime.Now.ToString("dd MMMM yyyy");
            var subject = $"{today} {notification.City} Hava Durumu Raporu";

            var contentHtml = $@"<html>
                                <body style=""font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #eef2f7; margin:0; padding:15px;"">
                                <div style=""max-width: 600px; margin: 40px auto; background-color: #ffffff; border-radius: 12px; box-shadow: 0 6px 20px rgba(0,0,0,0.15); overflow: hidden; border-top: 8px solid #3498db;"">

                                    <div style=""background: linear-gradient(90deg, #3498db 0%, #2980b9 100%); color: #fff; padding: 20px; text-align: center;"">
                                    <h1 style=""margin:0; font-size: 24px;"">Hava Durumu Raporu</h1>
                                    <p style=""margin: 5px 0 0;"">{notification.City.ToUpper()} - {DateTime.Now:dd MMMM yyyy}</p>
                                    </div>

                                    <div style=""padding: 20px; color: #2c3e50;"">
                                    <p style=""font-size: 16px;"">Merhaba <strong>{notification.User.Name}</strong>!</p>
                                    <p style=""font-size: 16px;"">Bugünlük hava durumu raporun hazır:</p>

                                    <div style=""text-align: center; margin: 20px 0;"">
                                        <img src=""https:{weatherRequest.ConditionIcon}"" alt=""Hava Durumu"" style=""width:80px;height:80px;"" />
                                        <p style=""font-size: 16px; margin-top: 10px;""><strong>{weatherRequest.Condition}</strong></p>
                                    </div>

                                    <ul style=""list-style: none; padding: 0; margin: 20px 0 0 0;"">
                                        <li style=""padding: 10px; background-color: #f1f6fb; margin-bottom: 10px; border-radius: 6px;"">
                                        <strong>Sıcaklık:</strong> {weatherRequest.TemperatureC}°C
                                        </li>
                                        <li style=""padding: 10px; background-color: #f1f6fb; margin-bottom: 10px; border-radius: 6px;"">
                                        <strong>Hissedilen:</strong> {weatherRequest.FeelsLikeC}°C
                                        </li>
                                        <li style=""padding: 10px; background-color: #f1f6fb; margin-bottom: 10px; border-radius: 6px;"">
                                        <strong>Nem:</strong> {weatherRequest.Humidity}%
                                        </li>
                                    </ul>
                                        <!-- 3 sütun: inline-block ile tam ortalı -->
                                        <div style=""text-align:center; margin:20px 0;"">
                                          <div style=""display:inline-block; width:120px; background-color:#f1f6fb; padding:10px; border-radius:6px; text-align:center; margin:0 5px;"">
                                            <strong>Maksimum:</strong><br /> {weatherRequest.MaxTempC}°C
                                          </div>
                                          <div style=""display:inline-block; width:120px; background-color:#f1f6fb; padding:10px; border-radius:6px; text-align:center; margin:0 5px;"">
                                            <strong>Ortalama:</strong><br /> {weatherRequest.AvgTempC}°C
                                          </div>
                                          <div style=""display:inline-block; width:120px; background-color:#f1f6fb; padding:10px; border-radius:6px; text-align:center; margin:0 5px;"">
                                            <strong>Minimum:</strong><br /> {weatherRequest.MinTempC}°C
                                          </div>
                                        </div>

                                    <div style=""text-align: center;"">
                                        <p style=""font-size: 16px;""><strong>Güzel günler geçirmeniz dileğiyle!</strong></p>
                                    </div>
                                    
                                    </div>

                                    <div style=""background-color: #f4f6f8; text-align: center; padding: 15px; font-size: 12px; color: #7f8c8d;"">
                                    © 2025 Hava Durumu Bildirim Servisi. Tüm hakları saklıdır.
                                    </div>

                                </div>
                                </body>
                            </html>";



            _logger.LogInformation("BuildMail Content: {content} ", contentHtml);

            await _sendMailApiClient.SendMailAsync(subject, contentHtml, notification.User.Email);
        }
    }
}
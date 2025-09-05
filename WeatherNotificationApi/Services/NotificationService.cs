using Microsoft.EntityFrameworkCore;
using WeatherNotificationApi.DTOs;
using WeatherNotificationApi.Models;

namespace WeatherNotificationApi.Services
{
    public class NotificationService
    {
        private readonly WeatherNotifierDbContext _context;

        public NotificationService(WeatherNotifierDbContext context)
        {
            _context = context;
        }

        public async Task<(bool isSuccess, string message)> SetNotificationAsync(CreateNotificationRequest request)
        {
            if (request.DailyNotification)
            {
                if (request.IsRainPreferred == true || request.TempGreaterThan.HasValue || request.TempLessThan.HasValue)
                    return (false, "Günlük bildirim ile diğer kriterler aynı anda seçilemez.");
            }
            else
            {
                if (request.IsRainPreferred == false && request.TempGreaterThan == null && request.TempLessThan == null)
                    return (false, "Bildirim alabilmek için en az bir kriter seçmelisiniz.");
            }

            var existingNotification = await _context.NotificationOptions.FirstOrDefaultAsync(n => n.UserId == request.UserId);
            if (existingNotification != null)
            {
                existingNotification.IsRainPreferred = request.IsRainPreferred;
                existingNotification.TempGreaterThan = request.TempGreaterThan;
                existingNotification.TempLessThan = request.TempLessThan;
                existingNotification.DailyNotification = request.DailyNotification;
                existingNotification.NotificationTime = request.NotificationTime;
                existingNotification.City = request.City;

                _context.NotificationOptions.Update(existingNotification);
            }
            else
            {
                var notification = new NotificationOption
                {
                    UserId = request.UserId,
                    IsRainPreferred = request.IsRainPreferred,
                    TempGreaterThan = request.TempGreaterThan,
                    TempLessThan = request.TempLessThan,
                    DailyNotification = request.DailyNotification,
                    NotificationTime = request.NotificationTime,
                    City = request.City
                };
                _context.NotificationOptions.Add(notification);
            }

            await _context.SaveChangesAsync();

            return (true, "Bildirim tercihi başarıyla kaydedildi.");

        }
    }
}
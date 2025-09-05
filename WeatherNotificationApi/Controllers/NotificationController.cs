using Microsoft.AspNetCore.Mvc;
using WeatherNotificationApi.DTOs;
using WeatherNotificationApi.Services;

namespace WeatherNotificationApi.Controllers
{
    [ApiController]
    [Route("api/notification")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationService _notificationService;

        public NotificationController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost("set")]
        public async Task<IActionResult> SetNotification([FromBody] CreateNotificationRequest request)
        {
            var (isSuccess, message) = await _notificationService.SetNotificationAsync(request);

            if (!isSuccess)
                return BadRequest(message);

            return Ok(message);
        }
    }
}
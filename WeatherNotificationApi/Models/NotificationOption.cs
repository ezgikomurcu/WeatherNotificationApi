using System;
using System.Collections.Generic;

namespace WeatherNotificationApi.Models;

public partial class NotificationOption
{
    public int OptionId { get; set; }

    public int UserId { get; set; }

    public bool? IsRainPreferred { get; set; }

    public int? TempGreaterThan { get; set; }

    public int? TempLessThan { get; set; }

    public bool? DailyNotification { get; set; }
    public string? City { get; set; }

    public TimeSpan? NotificationTime { get; set; }
    public virtual User User { get; set; } = null!;

}
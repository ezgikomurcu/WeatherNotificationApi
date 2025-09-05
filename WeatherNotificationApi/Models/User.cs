using System;
using System.Collections.Generic;

namespace WeatherNotificationApi.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public virtual ICollection<NotificationOption> NotificationOptions { get; set; } = new List<NotificationOption>();
}

namespace WeatherNotificationApi.DTOs
{
    public class WeatherRequest
    {
        // Forecast
        public string Date { get; set; }
        public float MaxTempC { get; set; }
        public float AvgTempC { get; set; }
        public float MinTempC { get; set; }

        // Current
        public string City { get; set; }
        public string LocalTime { get; set; }
        public float TemperatureC { get; set; }
        public float FeelsLikeC { get; set; }
        public string Condition { get; set; }
        public float Humidity { get; set; }
        public int ConditionCode { get; set; }
        public string ConditionIcon { get; set; }
    }
}
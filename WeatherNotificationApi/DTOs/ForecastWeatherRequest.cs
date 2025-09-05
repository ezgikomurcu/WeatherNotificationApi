using System.Text.Json.Serialization;

namespace WeatherNotificationApi.DTOs
{
    public class ForecastWeatherRequest
    {
        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("maxTempC")]
        public float MaxTempC { get; set; }

        [JsonPropertyName("avgTempC")]
        public float AvgTempC { get; set; }

        [JsonPropertyName("minTempC")]
        public float MinTempC { get; set; }
    }
}
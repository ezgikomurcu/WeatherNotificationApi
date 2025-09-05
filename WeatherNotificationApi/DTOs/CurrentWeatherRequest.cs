using System.Text.Json.Serialization;

public class CurrentWeatherRequest
{
    [JsonPropertyName("city")]
    public string City { get; set; }

    [JsonPropertyName("localTime")]
    public string LocalTime { get; set; }

    [JsonPropertyName("temperatureC")]
    public float TemperatureC { get; set; }

    [JsonPropertyName("feelsLikeC")]
    public float FeelsLikeC { get; set; }

    [JsonPropertyName("condition")]
    public string Condition { get; set; }

    [JsonPropertyName("humidity")]
    public float Humidity { get; set; }

    [JsonPropertyName("conditionCode")]
    public int ConditionCode { get; set; }

    [JsonPropertyName("conditionIcon")]
    public string ConditionIcon { get; set; }
}
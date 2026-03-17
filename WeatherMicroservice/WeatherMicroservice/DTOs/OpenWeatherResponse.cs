using System.Text.Json.Serialization;

namespace WeatherMicroservice.DTOs;

public record OpenWeatherResponse
{
    [JsonPropertyName("main")]
    public WeatherMainData Main { get; init; } = new();
}

public record WeatherMainData
{
    [JsonPropertyName("temp")] 
    public double Temp { get; init; }

    [JsonPropertyName("humidity")]
    public int Humidity { get; init; }
}
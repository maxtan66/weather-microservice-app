using System.Text.Json.Serialization;

namespace WeatherMicroservice.DTOs;

public record ForecastShortTermResponse
{
    [JsonPropertyName("list")]
    public List<ForecastShortTermItem> List { get; init; } = new();
}

public record ForecastShortTermItem
{
    [JsonPropertyName("dt_txt")]
    public string DateText { get; init; } = "";

    [JsonPropertyName("main")]
    public ForecastShortTermMain Main { get; init; } = new();
}

public record ForecastShortTermMain
{
    [JsonPropertyName("temp")]
    public double Temp { get; init; }

    [JsonPropertyName("humidity")]
    public int Humidity { get; init; }
}
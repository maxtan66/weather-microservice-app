namespace WeatherMicroservice.DTOs;

public record GeoResponse
{
    public string Name { get; init; } = string.Empty;
    public double Lat { get; init; }
    public double Lon { get; init; }
    public string Country { get; init; } = string.Empty;
}
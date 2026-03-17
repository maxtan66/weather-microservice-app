namespace WeatherMicroservice.Helpers;

public class CityHelper
{
    public static string NormalizeCity(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City name cannot be empty", nameof(city));

        return city.Trim().ToLowerInvariant();
    }
}
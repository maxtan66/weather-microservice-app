using WeatherMicroservice.Models;

namespace WeatherMicroservice.Clients;

public interface IOpenWeatherClient
{
    /// <summary>
    /// Fetches the 5-day short-term weather forecast for a specified city, with data provided in 3-hour intervals.
    /// </summary>
    /// <param name="city">The name of the city to fetch the forecast for.</param>
    /// <returns>A list of <see cref="ForecastWeatherShortTerm"/> objects representing the forecast.</returns>
    Task<List<ForecastWeatherShortTerm>> GetForecastWeatherShortTermAsync(string city);
    
    
    /// <summary>
    /// Fetches the current weather data for a specified city.
    /// </summary>
    /// <param name="city">The name of the city to fetch weather data for.</param>
    /// <returns>A <see cref="WeatherData"/> object containing the current weather information.</returns>
    Task<WeatherData> GetWeatherAsync(string city);
}
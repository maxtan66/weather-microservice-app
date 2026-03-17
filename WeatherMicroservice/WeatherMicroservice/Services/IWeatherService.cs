using WeatherMicroservice.Models;

namespace WeatherMicroservice.Services;

public interface IWeatherService
{
    Task<WeatherData> GetCurrentWeather(string city);
    Task<IEnumerable<WeatherData>> GetWeatherHistory(string city);
    Task<string> ExportWeatherCsv(string city);
    Task<List<ForecastWeatherShortTerm>> GetForecastShortTermAsync(string city);
}
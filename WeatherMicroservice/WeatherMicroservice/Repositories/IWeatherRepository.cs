using WeatherMicroservice.Models;

namespace WeatherMicroservice.Repositories;

public interface IWeatherRepository
{
    Task SaveAsync(WeatherData weather);
    Task<List<WeatherData>> GetByCityAsync(string city);
}
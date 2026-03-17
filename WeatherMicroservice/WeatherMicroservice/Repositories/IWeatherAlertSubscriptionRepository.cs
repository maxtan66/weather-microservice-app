using WeatherMicroservice.Models;

namespace WeatherMicroservice.Repositories;

public interface IWeatherAlertSubscriptionRepository
{
    Task AddAsync(WeatherAlertSubscription sub);
    Task<List<WeatherAlertSubscription>> GetByCityAsync(string city);
}
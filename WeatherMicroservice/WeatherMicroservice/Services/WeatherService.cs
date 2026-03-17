using System.Text;
using Microsoft.Extensions.Caching.Memory;
using WeatherMicroservice.Clients;
using WeatherMicroservice.Helpers;
using WeatherMicroservice.Models;
using WeatherMicroservice.Repositories;

namespace WeatherMicroservice.Services;

public class WeatherService : IWeatherService
{
    private readonly IWeatherRepository _weatherRepo;
    private readonly IWeatherAlertSubscriptionRepository _weatherAlertSubscriptionRepo;
    private readonly IOpenWeatherClient _client;
    private readonly IMemoryCache _cache;

    private static readonly TimeSpan CurrentWeatherCacheDuration = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan ForecastCacheDuration = TimeSpan.FromMinutes(10);
    
    public WeatherService(IWeatherRepository weatherRepo, 
                          IWeatherAlertSubscriptionRepository weatherAlertSubscriptionRepo, 
                          IOpenWeatherClient client, 
                          IMemoryCache cache)
    {
        _weatherRepo = weatherRepo;
        _weatherAlertSubscriptionRepo = weatherAlertSubscriptionRepo;
        _client = client;
        _cache = cache;
    }

    public async Task<WeatherData> GetCurrentWeather(string city)
    {
        city = CityHelper.NormalizeCity(city);
        
        string cacheKey = $"current_weather_{city}";
        
        if (_cache.TryGetValue(cacheKey, out WeatherData cachedWeather))
            return cachedWeather;

        var weather = await _client.GetWeatherAsync(city);
        
        await _weatherRepo.SaveAsync(weather);
        
        _cache.Set(cacheKey, weather, CurrentWeatherCacheDuration);
        
        return weather;
    }

    public async Task<IEnumerable<WeatherData>> GetWeatherHistory(string city)
    { 
        city = CityHelper.NormalizeCity(city);

        return await _weatherRepo.GetByCityAsync(city);
    }
        

    public async Task<string> ExportWeatherCsv(string city)
    {
        city = CityHelper.NormalizeCity(city);
        
        var records = await _weatherRepo.GetByCityAsync(city);
        
        var sb = new StringBuilder();
        
        sb.AppendLine("City,Temperature,Humidity,RecordedAt");
        sb.AppendLine(string.Join('\n', records.Select(r => $"{r.City},{r.Temperature},{r.Humidity},{r.RecordedAt:O}")));
        
        return sb.ToString();
    }
    
    public async Task<List<ForecastWeatherShortTerm>> GetForecastShortTermAsync(string city)
    {
        city = CityHelper.NormalizeCity(city);
        
        string cacheKey = $"forecast_{city}";
        
        if (_cache.TryGetValue(cacheKey, out List<ForecastWeatherShortTerm> cachedForecast))
            return cachedForecast;
        
        var forecast = await _client.GetForecastWeatherShortTermAsync(city);
        
        _cache.Set(cacheKey, forecast, ForecastCacheDuration);
        
        return forecast;
    }
    
    public async Task CheckAlertsAsync(WeatherData weather)
    {
        var alerts = await _weatherAlertSubscriptionRepo.GetByCityAsync(weather.City);

        foreach (var alert in alerts)
        {
            if (alert.MinTemperature.HasValue && weather.Temperature < alert.MinTemperature.Value)
            {
                Console.WriteLine($"[EMAIL ALERT] {alert.SubscriberEmail}: {alert.City} temperature dropped below {alert.MinTemperature.Value}°C");
            }
            if (alert.MaxTemperature.HasValue && weather.Temperature > alert.MaxTemperature.Value)
            {
                Console.WriteLine($"[EMAIL ALERT] {alert.SubscriberEmail}: {alert.City} temperature exceeded {alert.MaxTemperature.Value}°C");
            }
        }
    }
    
   

    
}
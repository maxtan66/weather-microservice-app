using System.Text.Json;
using WeatherMicroservice.DTOs;
using WeatherMicroservice.Helpers;
using WeatherMicroservice.Models;

namespace WeatherMicroservice.Clients;

public class OpenWeatherClient : IOpenWeatherClient
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _geoUrl;
    private readonly string _weatherUrl;

    public OpenWeatherClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        
        _geoUrl = config["OpenWeather:GeoUrl"]
                  ?? throw new Exception("GeoUrl is missing in configuration");

        _weatherUrl = config["OpenWeather:WeatherUrl"]
                      ?? throw new Exception("WeatherUrl is missing in configuration");

        _apiKey = config.GetValue<string>("OpenWeather:ApiKey")
                  ?? throw new Exception("OpenWeather API key is missing");
    }

    public async Task<WeatherData> GetWeatherAsync(string city)
    {
        city = CityHelper.NormalizeCity(city);
        
        var location = await GetLocationAsync(city);

        if (location == null)
            throw new Exception($"City '{city}' not found");
        
        var weatherUrl = $"{_weatherUrl}/weather?lat={location.Lat}&lon={location.Lon}&appid={_apiKey}&units=metric";
        
        var weatherResult = await _http.GetFromJsonAsync<OpenWeatherResponse>(weatherUrl);
        
        if (weatherResult == null)
            throw new Exception("Weather API returned no data");
        
        return new WeatherData
        {
            City = city,
            Temperature = weatherResult.Main.Temp,
            Humidity = weatherResult.Main.Humidity,
            RecordedAt = DateTime.UtcNow
        };
    }
    
    public async Task<List<ForecastWeatherShortTerm>> GetForecastWeatherShortTermAsync(string city)
    {
        city = CityHelper.NormalizeCity(city);
        
        var location = await GetLocationAsync(city);

        if (location == null)
            throw new Exception($"City '{city}' not found");

        var forecastUrl = $"{_weatherUrl}/forecast?lat={location.Lat}&lon={location.Lon}&appid={_apiKey}&units=metric";

        var forecastShortTermResult = await _http.GetFromJsonAsync<ForecastShortTermResponse>(forecastUrl);
        
        if (forecastShortTermResult?.List == null)
            return new List<ForecastWeatherShortTerm>();

        return forecastShortTermResult.List
            .Take(3)
            .Select(x => new ForecastWeatherShortTerm
            {
                Date = DateTime.Parse(x.DateText),
                Temperature = x.Main.Temp,
                Humidity = x.Main.Humidity
            })
            .ToList();
    }
    
    private async Task<GeoResponse?> GetLocationAsync(string city)
    {
        city = CityHelper.NormalizeCity(city);

        var geoUrl = $"{_geoUrl}?q={city}&appid={_apiKey}";

        var geoResult = await _http.GetFromJsonAsync<List<GeoResponse>>(geoUrl);

        return geoResult?.FirstOrDefault();
    }
    
    
}
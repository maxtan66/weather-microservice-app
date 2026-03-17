using Microsoft.Extensions.Caching.Memory;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using Moq;
using WeatherMicroservice.Clients;
using WeatherMicroservice.Models;
using WeatherMicroservice.Repositories;
using WeatherMicroservice.Services;

namespace WeatherMicroservice.Tests;

public class WeatherServiceTests
{
    private readonly Mock<IWeatherRepository> _mockWeatherRepo;
    private readonly Mock<IOpenWeatherClient> _mockWeatherClient;
    private readonly Mock<IWeatherAlertSubscriptionRepository> _mockWeatherAlertRepo;
    private readonly IMemoryCache _memoryCache; 



    private readonly WeatherService _service;
    
    private const string TestCity = "kuala lumpur";


    public WeatherServiceTests()
    {
        _mockWeatherRepo = new Mock<IWeatherRepository>();
        _mockWeatherClient = new Mock<IOpenWeatherClient>();
        _mockWeatherAlertRepo = new Mock<IWeatherAlertSubscriptionRepository>();

        _memoryCache = new MemoryCache(new MemoryCacheOptions()); 

        _service = new WeatherService( _mockWeatherRepo.Object, 
                                       _mockWeatherAlertRepo.Object, 
                                       _mockWeatherClient.Object, 
                                       _memoryCache);
    }
    
    private ForecastWeatherShortTerm CreateForecast()
        => new ForecastWeatherShortTerm
        {
            Date = DateTime.Today,
            Temperature = 30,
            Humidity = 70
        };

    private WeatherData CreateWeather(double temp = 30, int humidity = 70) 
        => new WeatherData
        {
            City = TestCity, 
            Temperature = temp, 
            Humidity = humidity, 
            RecordedAt = DateTime.UtcNow
        };


    [Fact]
    public async Task GetShortTermForecastAsync_ReturnsMappedResult()
    {
        _mockWeatherClient.Setup(c => c.GetForecastWeatherShortTermAsync(TestCity))
            .ReturnsAsync(new List<ForecastWeatherShortTerm> { CreateForecast() });

        var result = await _service.GetForecastShortTermAsync(TestCity);

        Assert.Single(result);
        Assert.Equal(30, result[0].Temperature);
        Assert.Equal(70, result[0].Humidity);
    }
    
    [Fact]
    public async Task GetShortTermForecastAsync_EmptyCity_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetForecastShortTermAsync("  "));
    }
    
    [Fact]
    public async Task GetShortTermForecastAsync_CacheHit_ReturnsCachedValue()
    {
        var normalizedCity = "kuala lumpur";
        var forecast = new List<ForecastWeatherShortTerm> { CreateForecast() };
        
        _memoryCache.Set($"forecast_{normalizedCity}", forecast, TimeSpan.FromMinutes(5));
        
        var result = await _service.GetForecastShortTermAsync("KUALA LUMPUR  ");

        Assert.Single(result);
        Assert.Equal(30, result[0].Temperature);
        Assert.Equal(70, result[0].Humidity);

        _mockWeatherClient.Verify(c => c.GetForecastWeatherShortTermAsync(It.IsAny<string>()), Times.Never);
    }
    
    [Fact]
    public async Task GetShortTermForecastAsync_NormalizesCityBeforeCaching()
    {
        var rawCity = " Kuala Lumpur  ";
        var normalizedCity = "kuala lumpur";
        var forecast = new List<ForecastWeatherShortTerm> { CreateForecast() };
        
        _mockWeatherClient.Setup(c => c.GetForecastWeatherShortTermAsync(normalizedCity))
            .ReturnsAsync(forecast);

        var result = await _service.GetForecastShortTermAsync(rawCity);

        Assert.Single(result);
        _mockWeatherClient.Verify(c => c.GetForecastWeatherShortTermAsync(normalizedCity), Times.Once);
        
        Assert.True(_memoryCache.TryGetValue($"forecast_{normalizedCity}", out List<ForecastWeatherShortTerm>? cachedForecast));
        Assert.Equal(forecast, cachedForecast);
    }
    
    [Fact]
    public async Task GetCurrentWeather_ReturnsWeatherAndSaves()
    {
        var weather = CreateWeather();
        _mockWeatherClient.Setup(c => c.GetWeatherAsync(TestCity))
            .ReturnsAsync(weather);

        var result = await _service.GetCurrentWeather(TestCity);

        Assert.Equal(weather.Temperature, result.Temperature);
        Assert.Equal(weather.Humidity, result.Humidity);

        _mockWeatherRepo.Verify(r => r.SaveAsync(weather), Times.Once);
        
        Assert.True(_memoryCache.TryGetValue($"current_weather_{TestCity.Trim().ToLower()}", out WeatherData? cachedWeather));
        Assert.Equal(weather, cachedWeather);
    }

    [Fact]
    public async Task GetCurrentWeather_CacheHit_ReturnsCachedValue()
    {
        var weather = CreateWeather();
        
        _memoryCache.Set($"current_weather_{TestCity.Trim().ToLower()}", weather, TimeSpan.FromMinutes(5));

        var result = await _service.GetCurrentWeather(TestCity);

        Assert.Equal(weather.Temperature, result.Temperature);
        Assert.Equal(weather.Humidity, result.Humidity);

        _mockWeatherClient.Verify(c => c.GetWeatherAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetCurrentWeather_EmptyCity_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetCurrentWeather("  "));
    }
    
    [Fact]
    public async Task GetWeatherHistory_ReturnsData()
    {
        var history = new List<WeatherData>
        {
            CreateWeather(), 
            CreateWeather(25, 60) 
        };
        _mockWeatherRepo.Setup(r => r.GetByCityAsync(TestCity))
            .ReturnsAsync(history);

        var result = (await _service.GetWeatherHistory(TestCity)).ToList(); 

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetWeatherHistory_EmptyCity_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetWeatherHistory(" "));
    }
    
    [Fact]
    public async Task ExportWeatherCsv_ReturnsCorrectCsv()
    {
        var records = new List<WeatherData>
        {
            CreateWeather(),
            CreateWeather(25, 60)
        };

        _mockWeatherRepo.Setup(r => r.GetByCityAsync(TestCity))
            .ReturnsAsync(records);

        var csv = await _service.ExportWeatherCsv(TestCity);

        Assert.Contains("City,Temperature,Humidity,RecordedAt", csv);
        Assert.Contains("30,70", csv);
        Assert.Contains("25,60", csv);
    }
    
    public async Task ExportWeatherCsv_EmptyCity_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.ExportWeatherCsv(""));
    }
    
    [Fact]
    public async Task CheckAlertsAsync_TriggersMinTemperatureAlert()
    {
        var weather = CreateWeather(10);
        var alerts = new List<WeatherAlertSubscription>
        {
            new WeatherAlertSubscription { City = TestCity, SubscriberEmail = "test@example.com", MinTemperature = 15 }
        };
        _mockWeatherAlertRepo.Setup(r => r.GetByCityAsync(TestCity))
            .ReturnsAsync(alerts);

        using var consoleOutput = new ConsoleOutput();
        await _service.CheckAlertsAsync(weather);

        Assert.Contains("temperature dropped below 15°C", consoleOutput.GetOutput());
    }

    [Fact]
    public async Task CheckAlertsAsync_TriggersMaxTemperatureAlert()
    {
        var weather = CreateWeather(35);
        var alerts = new List<WeatherAlertSubscription>
        {
            new WeatherAlertSubscription { City = TestCity, SubscriberEmail = "test@example.com", MaxTemperature = 30 }
        };
        _mockWeatherAlertRepo.Setup(r => r.GetByCityAsync(TestCity))
            .ReturnsAsync(alerts);

        using var consoleOutput = new ConsoleOutput();
        await _service.CheckAlertsAsync(weather);

        Assert.Contains("temperature exceeded 30°C", consoleOutput.GetOutput());
    }

    [Fact]
    public async Task CheckAlertsAsync_NoAlert_WhenWithinRange()
    {
        var weather = CreateWeather(25);
        var alerts = new List<WeatherAlertSubscription>
        {
            new WeatherAlertSubscription { City = TestCity, SubscriberEmail = "test@example.com", MinTemperature = 20, MaxTemperature = 30 }
        };
        _mockWeatherAlertRepo.Setup(r => r.GetByCityAsync(TestCity))
            .ReturnsAsync(alerts);

        using var consoleOutput = new ConsoleOutput();
        await _service.CheckAlertsAsync(weather);

        Assert.Equal(string.Empty, consoleOutput.GetOutput());
    }
    
    public sealed class ConsoleOutput : IDisposable
    {
        private readonly StringWriter _stringWriter;
        private readonly TextWriter _originalOutput;

        public ConsoleOutput()
        {
            _stringWriter = new StringWriter();
            _originalOutput = Console.Out;
            Console.SetOut(_stringWriter);
        }

        public string GetOutput() => _stringWriter.ToString();

        public void Dispose()
        {
            Console.SetOut(_originalOutput);
            _stringWriter.Dispose();
        }
    }
}
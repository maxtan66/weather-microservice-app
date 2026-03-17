using System.Text;
using Microsoft.AspNetCore.Mvc;
using WeatherMicroservice.Models;
using WeatherMicroservice.Services;

namespace WeatherMicroservice.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _service;
    
    public WeatherController(IWeatherService service)
    {
        _service = service;
    }

    /// <summary>
    /// Get current weather for a city.
    /// </summary>
    [HttpGet("current")]
    public async Task<IActionResult> Current([FromQuery] string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return BadRequest("City is required.");

        var weather = await _service.GetCurrentWeather(city);
        return Ok(weather);
    }

    /// <summary>
    /// Get weather history for a city.
    /// </summary>
    [HttpGet("history")]
    public async Task<IActionResult> History([FromQuery] string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return BadRequest("City is required.");

        var history = await _service.GetWeatherHistory(city);
        return Ok(history);
    }

    /// <summary>
    /// Export weather history as CSV.
    /// </summary>
    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return BadRequest("City is required.");

        var csv = await _service.ExportWeatherCsv(city);

        return File(
            Encoding.UTF8.GetBytes(csv),
            "text/csv",
            $"weather-{city}-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv"
        ); 
    }
    
    /// <summary>
    /// Get short-term weather forecast.
    /// </summary>
    [HttpGet("forecast/short-term")]
    public async Task<IActionResult> GetShortTermForecast([FromQuery] string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return BadRequest("City is required.");

        var forecast = await _service.GetForecastShortTermAsync(city);

        return Ok(new
        {
            city,
            forecast
        });
    }
}
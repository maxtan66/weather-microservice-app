using Microsoft.AspNetCore.Mvc;
using WeatherMicroservice.Models;
using WeatherMicroservice.Repositories;

namespace WeatherMicroservice.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherAlertsController : ControllerBase
{
    private readonly IWeatherAlertSubscriptionRepository _repo;

    public WeatherAlertsController(IWeatherAlertSubscriptionRepository repo)
    {
        _repo = repo;
    }

    
    /// <summary>
    /// Subscribe to weather alerts for a specific city.
    /// </summary>
    /// <param name="sub">Weather alert subscription details.</param>
    /// <returns>Subscription confirmation.</returns>
    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] WeatherAlertSubscription sub)
    {
        await _repo.AddAsync(sub);
        
        return CreatedAtAction(nameof(GetByCity), new { city = sub.City }, sub);
    }

    /// <summary>
    /// Get weather alert subscriptions for a specific city.
    /// </summary>
    /// <param name="city">City name.</param>
    /// <returns>List of subscriptions.</returns>
    [HttpGet("{city}")]
    public async Task<IActionResult> GetByCity(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return BadRequest("City is required.");
        
        var alerts = await _repo.GetByCityAsync(city);
        
        if (!alerts.Any())
            return NotFound($"No alerts found for city '{city}'");
        
        return Ok(alerts);
    }
}
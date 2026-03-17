using Microsoft.EntityFrameworkCore;
using WeatherMicroservice.Data;
using WeatherMicroservice.Helpers;
using WeatherMicroservice.Models;

namespace WeatherMicroservice.Repositories;

public class WeatherAlertSubscriptionRepository : IWeatherAlertSubscriptionRepository
{
    private readonly AppDbContext _context;

    public WeatherAlertSubscriptionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(WeatherAlertSubscription sub)
    {
        sub.City = CityHelper.NormalizeCity(sub.City);
        
        _context.WeatherAlertSubscriptions.Add(sub);
        
        await _context.SaveChangesAsync();
    }

    public async Task<List<WeatherAlertSubscription>> GetByCityAsync(string city)
    {
        city = CityHelper.NormalizeCity(city);
        
        return await _context.WeatherAlertSubscriptions
            .Where(a => a.City== city)
            .ToListAsync();
    }
}
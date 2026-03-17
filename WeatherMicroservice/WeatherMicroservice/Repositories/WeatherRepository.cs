using Microsoft.EntityFrameworkCore;
using WeatherMicroservice.Data;
using WeatherMicroservice.Models;

namespace WeatherMicroservice.Repositories;

public class WeatherRepository : IWeatherRepository
{
    
    private readonly AppDbContext _context;
    private readonly List<WeatherAlertSubscription> _alerts = new();

    public WeatherRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task SaveAsync(WeatherData weather)
    {
        _context.WeatherData.Add(weather);
        
        await _context.SaveChangesAsync();
    }

    public async Task<List<WeatherData>> GetByCityAsync(string city)
    {
        var query = _context.WeatherData.Where(w => w.City == city);

        return await query.ToListAsync();;
    }
    
}
using Microsoft.EntityFrameworkCore;
using WeatherMicroservice.Models;

namespace WeatherMicroservice.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    
    public DbSet<WeatherData> WeatherData { get; set; } = null!;
    public DbSet<WeatherAlertSubscription> WeatherAlertSubscriptions { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<WeatherAlertSubscription>()
            .HasIndex(a => a.City);
    }
    
}
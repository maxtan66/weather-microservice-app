using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WeatherMicroservice.Models;

[Index(nameof(City))]
public class WeatherAlertSubscription
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string SubscriberEmail { get; set; } = string.Empty; 
    
    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;
    public double? MinTemperature { get; set; }
    public double? MaxTemperature { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
} 
using System.ComponentModel.DataAnnotations;

namespace WeatherMicroservice.Models;

public  class WeatherData
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public int Humidity { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}
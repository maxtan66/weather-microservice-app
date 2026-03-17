namespace WeatherMicroservice.Models;

public class ForecastWeatherShortTerm
{
    public DateTime Date { get; set; }
    public double Temperature { get; set; }
    public int Humidity { get; set; }
}
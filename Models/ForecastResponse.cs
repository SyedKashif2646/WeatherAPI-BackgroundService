namespace WeatherService.Models
{
    public class ForecastResponse
    {
        public string Location { get; set; }
        public List<DailyForecastEntity> Forecasts { get; set; }
    }
}

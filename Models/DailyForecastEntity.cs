namespace WeatherService.Models
{
    public class DailyForecastEntity
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public DateTime Date { get; set; }
        public double MinTemp { get; set; }
        public double MaxTemp { get; set; }
        public double Humidity { get; set; }
        public string Conditions { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

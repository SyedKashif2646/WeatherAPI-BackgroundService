namespace WeatherService.Models
{
    public class WeatherRecord
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public double WindSpeed { get; set; }
        public string Conditions { get; set; }
        public DateTime RecordedAt { get; set; }
    }
}

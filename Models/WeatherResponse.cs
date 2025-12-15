namespace WeatherService.Models
{
    public class WeatherResponse
    {
        public string ResolvedAddress { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public string Conditions { get; set; }
        public double WindSpeed { get; set; }
    }
}

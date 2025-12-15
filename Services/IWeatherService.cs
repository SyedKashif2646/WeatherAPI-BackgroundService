using WeatherService.Models;

namespace WeatherService.Services
{
    public interface IWeatherService
    {
        Task<WeatherResponse> GetWeatherAsync(string location);
        Task<ForecastResponse> Get7DayForecastAsync(string location);

    }
}

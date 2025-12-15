using Microsoft.AspNetCore.Mvc;
using WeatherService.Services;

namespace WeatherService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        // Current weather
        [HttpGet("{location}")]
        public async Task<IActionResult> GetWeather(string location)
        {
            var weather = await _weatherService.GetWeatherAsync(location);
            return Ok(weather);
        }

        // ✅ 7-Day Forecast
        //[HttpGet("{location}/forecast")]
        //public async Task<IActionResult> Get7DayForecast(string location)
        //{
        //    var forecast = await _weatherService.Get7DayForecastAsync(location);
        //    return Ok(forecast);
        //}
    }
}

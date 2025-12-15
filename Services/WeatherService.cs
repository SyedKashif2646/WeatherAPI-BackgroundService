using System.Text.Json;
using WeatherService.Data;
using WeatherService.Models;

namespace WeatherService.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly WeatherDbContext _db;

        public WeatherService(
            HttpClient httpClient,
            IConfiguration configuration,
            WeatherDbContext db)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _db = db;
        }

        public async Task<WeatherResponse> GetWeatherAsync(string location)
        {
            var url = BuildUrl(location);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(json);

            var current = document.RootElement.GetProperty("currentConditions");

            var weatherRecord = new WeatherRecord
            {
                Location = location,
                Temperature = current.GetProperty("temp").GetDouble(),
                Humidity = current.GetProperty("humidity").GetDouble(),
                WindSpeed = current.GetProperty("windspeed").GetDouble(),
                Conditions = current.GetProperty("conditions").GetString(),
                RecordedAt = DateTime.UtcNow
            };

            _db.WeatherRecords.Add(weatherRecord);
            await _db.SaveChangesAsync();

            return new WeatherResponse
            {
                ResolvedAddress = document.RootElement.GetProperty("resolvedAddress").GetString(),
                Temperature = weatherRecord.Temperature,
                Humidity = weatherRecord.Humidity,
                WindSpeed = weatherRecord.WindSpeed,
                Conditions = weatherRecord.Conditions
            };
        }

        public async Task<ForecastResponse> Get7DayForecastAsync(string location)
        {
            var url = BuildUrl(location);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(json);

            var days = document.RootElement.GetProperty("days");
            var forecastList = new List<DailyForecastEntity>();

            foreach (var day in days.EnumerateArray().Take(7))
            {
                var entity = new DailyForecastEntity
                {
                    Location = location,
                    Date = DateTime.Parse(day.GetProperty("datetime").GetString()),
                    MinTemp = day.GetProperty("tempmin").GetDouble(),
                    MaxTemp = day.GetProperty("tempmax").GetDouble(),
                    Humidity = day.GetProperty("humidity").GetDouble(),
                    Conditions = day.GetProperty("conditions").GetString(),
                    CreatedAt = DateTime.UtcNow
                };

                _db.DailyForecasts.Add(entity);

                forecastList.Add(new DailyForecastEntity
                {
                    Date = entity.Date,
                    MinTemp = entity.MinTemp,
                    MaxTemp = entity.MaxTemp,
                    Humidity = entity.Humidity,
                    Conditions = entity.Conditions
                });
            }

            await _db.SaveChangesAsync();

            return new ForecastResponse
            {
                Location = document.RootElement.GetProperty("resolvedAddress").GetString(),
                Forecasts = forecastList
            };
        }

        private string BuildUrl(string location)
        {
            var baseUrl = _configuration["VisualCrossing:BaseUrl"];
            var apiKey = _configuration["VisualCrossing:ApiKey"];
            return $"{baseUrl}/{location}?unitGroup=metric&key={apiKey}&contentType=json";
        }
    }
}

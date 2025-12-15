using WeatherService.Services;

namespace WeatherService.BackgroundServices
{
    public class WeatherBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<WeatherBackgroundService> _logger;

        public WeatherBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<WeatherBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var weatherService = scope.ServiceProvider
                        .GetRequiredService<IWeatherService>();

                    _logger.LogInformation("Weather background job started");

                    // 🔁 CALL SERVICE DIRECTLY (NO CONTROLLER)
                    await weatherService.Get7DayForecastAsync("Karachi");

                    _logger.LogInformation("Weather data saved successfully");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Weather background job failed");
                }

                // ⏱ Wait 24 hours
                await Task.Delay(TimeSpan.FromMinutes(24), stoppingToken);
            }
        }
    }
}

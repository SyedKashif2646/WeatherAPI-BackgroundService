using Microsoft.EntityFrameworkCore;
using WeatherService.BackgroundServices;
using WeatherService.Data;
using WeatherService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWindowsService();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<WeatherDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<IWeatherService, WeatherService.Services.WeatherService>();
//builder.Services.AddHostedService<WeatherService.BackgroundServices.WeatherBackgroundService>();
//builder.Services.AddHostedService<WeatherService.BackgroundServices.WeatherBackgroundService>();
builder.Services.AddHostedService<WeatherBackgroundService>();



var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

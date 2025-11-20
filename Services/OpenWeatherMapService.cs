using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Lumera.Models;

namespace Lumera.Services;

public class OpenWeatherMapService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private const string BASE_URL = "https://api.openweathermap.org/data/2.5";

    public OpenWeatherMapService(string apiKey)
    {
        _apiKey = apiKey;
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
    }


    public async Task<WeatherData?> GetCurrentWeatherAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return null;

        try
        {
            var url = $"{BASE_URL}/weather?q={Uri.EscapeDataString(city)}&appid={_apiKey}&units=metric";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Weather API Error: {response.StatusCode} - {errorContent}");
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            var weather = JsonSerializer.Deserialize<WeatherData>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return weather;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching weather: {ex.Message}");
            return null;
        }
    }


    public async Task<WeatherForecastResponse?> GetForecastAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return null;

        try
        {
            var url = $"{BASE_URL}/forecast?q={Uri.EscapeDataString(city)}&appid={_apiKey}&units=metric";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Forecast API Error: {response.StatusCode} - {errorContent}");
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            var forecast = JsonSerializer.Deserialize<WeatherForecastResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return forecast;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching forecast: {ex.Message}");
            return null;
        }
    }


    public List<DailyForecast> GetDailyForecasts(WeatherForecastResponse? forecastResponse, int days = 5)
    {
        var dailyForecasts = new List<DailyForecast>();

        if (forecastResponse?.List == null || forecastResponse.List.Count == 0)
            return dailyForecasts;

        var groupedByDay = forecastResponse.List
            .GroupBy(item => item.DateTime.Date)
            .Take(days);

        foreach (var dayGroup in groupedByDay)
        {
            var items = dayGroup.ToList();
            var midDayItem = items.OrderBy(i => Math.Abs((i.DateTime.Hour - 12))).First();

            var daily = new DailyForecast
            {
                Date = dayGroup.Key,
                DayName = dayGroup.Key.ToString("dddd"),
                ShortDate = dayGroup.Key.ToString("MMM dd"),
                TempMin = items.Min(i => i.Main?.Temp ?? 0),
                TempMax = items.Max(i => i.Main?.Temp ?? 0),
                IconCode = midDayItem.IconCode,
                Description = midDayItem.Description
            };

            dailyForecasts.Add(daily);
        }

        return dailyForecasts;
    }


}

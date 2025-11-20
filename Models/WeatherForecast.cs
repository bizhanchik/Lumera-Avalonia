using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace Lumera.Models;

/// <summary>
/// 5-day weather forecast from OpenWeatherMap API
/// </summary>
public class WeatherForecastResponse
{
    [JsonPropertyName("list")]
    public List<ForecastItem>? List { get; set; }

    [JsonPropertyName("city")]
    public CityInfo? City { get; set; }
}

public class ForecastItem
{
    [JsonPropertyName("dt")]
    public long Timestamp { get; set; }

    [JsonPropertyName("main")]
    public MainWeatherInfo? Main { get; set; }

    [JsonPropertyName("weather")]
    public WeatherDescription[]? Weather { get; set; }

    [JsonPropertyName("wind")]
    public WindInfo? Wind { get; set; }

    [JsonPropertyName("dt_txt")]
    public string DateTimeText { get; set; } = string.Empty;

    // Computed properties for UI
    public DateTime DateTime => DateTimeOffset.FromUnixTimeSeconds(Timestamp).LocalDateTime;
    public string DayOfWeek => DateTime.ToString("dddd");
    public string ShortDate => DateTime.ToString("MMM dd");
    public string Time => DateTime.ToString("HH:mm");
    public string Temperature => Main != null ? $"{Math.Round(Main.Temp)}°" : "--";
    public string Description => Weather?.FirstOrDefault()?.Description ?? "--";
    public string IconCode => Weather?.FirstOrDefault()?.Icon ?? "01d";
    public string IconUrl => $"https://openweathermap.org/img/wn/{IconCode}@2x.png";
}

public class CityInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    [JsonPropertyName("timezone")]
    public int Timezone { get; set; }
}

/// <summary>
/// Daily forecast summary (aggregated from 3-hour intervals)
/// </summary>
public class DailyForecast
{
    public DateTime Date { get; set; }
    public string DayName { get; set; } = string.Empty;
    public string ShortDate { get; set; } = string.Empty;
    public double TempMin { get; set; }
    public double TempMax { get; set; }
    public string IconCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Computed properties
    public string TemperatureRange => $"{Math.Round(TempMin)}° / {Math.Round(TempMax)}°";
    public string IconUrl => $"https://openweathermap.org/img/wn/{IconCode}@2x.png";
}

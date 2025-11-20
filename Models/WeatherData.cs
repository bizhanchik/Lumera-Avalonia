using System;
using System.Linq;
using System.Text.Json.Serialization;

namespace Lumera.Models;

/// <summary>
/// Current weather data from OpenWeatherMap API
/// </summary>
public class WeatherData
{
    [JsonPropertyName("name")]
    public string CityName { get; set; } = string.Empty;

    [JsonPropertyName("main")]
    public MainWeatherInfo? Main { get; set; }

    [JsonPropertyName("weather")]
    public WeatherDescription[]? Weather { get; set; }

    [JsonPropertyName("wind")]
    public WindInfo? Wind { get; set; }

    [JsonPropertyName("clouds")]
    public CloudsInfo? Clouds { get; set; }

    [JsonPropertyName("dt")]
    public long Timestamp { get; set; }

    // Computed properties for UI
    public string Temperature => Main != null ? $"{Math.Round(Main.Temp)}°C" : "--";
    public string FeelsLike => Main != null ? $"{Math.Round(Main.FeelsLike)}°C" : "--";
    public string Description => Weather?.FirstOrDefault()?.Description?.ToUpper() ?? "NO DATA";
    public string IconCode => Weather?.FirstOrDefault()?.Icon ?? "01d";
    public string IconUrl => $"https://openweathermap.org/img/wn/{IconCode}@2x.png";
    public string Humidity => Main != null ? $"{Main.Humidity}%" : "--";
    public string WindSpeed => Wind != null ? $"{Math.Round(Wind.Speed)} m/s" : "--";
}

public class MainWeatherInfo
{
    [JsonPropertyName("temp")]
    public double Temp { get; set; }

    [JsonPropertyName("feels_like")]
    public double FeelsLike { get; set; }

    [JsonPropertyName("humidity")]
    public int Humidity { get; set; }

    [JsonPropertyName("pressure")]
    public int Pressure { get; set; }

    [JsonPropertyName("temp_min")]
    public double TempMin { get; set; }

    [JsonPropertyName("temp_max")]
    public double TempMax { get; set; }
}

public class WeatherDescription
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("main")]
    public string Main { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;
}

public class WindInfo
{
    [JsonPropertyName("speed")]
    public double Speed { get; set; }

    [JsonPropertyName("deg")]
    public int Deg { get; set; }
}

public class CloudsInfo
{
    [JsonPropertyName("all")]
    public int All { get; set; }
}

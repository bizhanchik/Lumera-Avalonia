using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Lumera.Models;

namespace Lumera.Services;

public class ChatGPTService
{
    private readonly HttpClient _httpClient;
    private const string API_URL = "https://api.openai.com/v1/chat/completions";

    public ChatGPTService(string apiKey)
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(60)
        };
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<string?> GenerateOutfitAdviceAsync(WeatherData weatherData)
    {
        if (weatherData == null)
            return null;

        try
        {
            var prompt = BuildWeatherPrompt(weatherData);
            var response = await SendChatCompletionAsync(prompt);
            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ChatGPT Error: {ex.Message}");
            return null;
        }
    }

    private string BuildWeatherPrompt(WeatherData weather)
    {
        var temp = weather.Main?.Temp ?? 0;
        var feelsLike = weather.Main?.FeelsLike ?? 0;
        var description = weather.Description;
        var humidity = weather.Main?.Humidity ?? 0;
        var windSpeed = weather.Wind?.Speed ?? 0;

        return $@"You are a professional fashion stylist. Based on the following weather conditions, provide concise outfit recommendations (3-4 sentences max):

Weather in {weather.CityName}:
- Temperature: {Math.Round(temp)}°C (feels like {Math.Round(feelsLike)}°C)
- Condition: {description}
- Humidity: {humidity}%
- Wind: {Math.Round(windSpeed)} m/s

Provide practical clothing advice that matches these conditions. Be specific about clothing types, layers, and accessories. Keep it friendly and casual.";
    }

    private async Task<string?> SendChatCompletionAsync(string userMessage)
    {
        try
        {
            var requestBody = new
            {
                model = "gpt-4o-mini",
                messages = new[]
                {
                    new { role = "system", content = "You are a helpful fashion advisor providing practical outfit recommendations based on weather." },
                    new { role = "user", content = userMessage }
                },
                max_tokens = 300,
                temperature = 0.7
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(API_URL, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"ChatGPT API Error: {response.StatusCode} - {errorContent}");
                return null;
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(responseJson);
            var root = document.RootElement;

            if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
            {
                var message = choices[0].GetProperty("message");
                return message.GetProperty("content").GetString();
            }

            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in ChatGPT request: {ex.Message}");
            return null;
        }
    }


}

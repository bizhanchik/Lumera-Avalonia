using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using Lumera.Models;

namespace Lumera.Services;

public class GeminiImageService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private const string GEMINI_URL ="https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-image:generateContent";

    public GeminiImageService(string apiKey)
    {
        _apiKey = apiKey;
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(2)
        };
    }


    public async Task<Bitmap?> GenerateOutfitImageAsync(WeatherData weatherData, string textAdvice)
    {
        if (weatherData == null || string.IsNullOrWhiteSpace(textAdvice))
            return null;

        try
        {
            var prompt = BuildImagePrompt(weatherData, textAdvice);
            Console.WriteLine($"Generating outfit image with Gemini...");
            Console.WriteLine($"Prompt: {prompt.Substring(0, Math.Min(150, prompt.Length))}...");

            var imageBase64 = await GenerateImageWithGeminiAsync(prompt);

            if (!string.IsNullOrEmpty(imageBase64))
            {
                var imageBytes = Convert.FromBase64String(imageBase64);
                using var ms = new MemoryStream(imageBytes);
                Console.WriteLine($"Image generated successfully! Size: {imageBytes.Length} bytes");
                return new Bitmap(ms);
            }

            Console.WriteLine("No image data received from Gemini");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Image Generation Error: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }
            return null;
        }
    }

    private string BuildImagePrompt(WeatherData weather, string advice)
    {
        var temp = weather.Main?.Temp ?? 0;
        var condition = weather.Description;

        return $"Generate a photorealistic image of a complete fashion outfit for {Math.Round(temp)}°C {condition} weather. " +
               $"The outfit should include: {advice}. " +
               $"Style: Professional fashion photography, clean white background, flat lay arrangement, top-down view, " +
               $"neatly organized clothing items and accessories.";
    }

    private async Task<string?> GenerateImageWithGeminiAsync(string prompt)
    {
        try
        {
            var url = $"{GEMINI_URL}?key={_apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.7,
                    topK = 40,
                    topP = 0.95,
                    maxOutputTokens = 8192,
                    responseMimeType = "text/plain"
                }
            };

            var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
            {
                WriteIndented = false
            });

            Console.WriteLine($"Request URL: {GEMINI_URL}");
            Console.WriteLine($"Request body length: {json.Length}");

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Gemini API Error: {response.StatusCode}");
                Console.WriteLine($"Response: {responseContent}");
                return null;
            }

            Console.WriteLine($"Response received, length: {responseContent.Length}");

            using var document = JsonDocument.Parse(responseContent);
            var root = document.RootElement;

            if (root.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
            {
                var firstCandidate = candidates[0];

                if (firstCandidate.TryGetProperty("content", out var contentObj))
                {
                    if (contentObj.TryGetProperty("parts", out var parts))
                    {
                        foreach (var part in parts.EnumerateArray())
                        {
                            if (part.TryGetProperty("inlineData", out var inlineData))
                            {
                                if (inlineData.TryGetProperty("data", out var imageData))
                                {
                                    var base64String = imageData.GetString();
                                    Console.WriteLine($"Found image data, length: {base64String?.Length ?? 0}");
                                    return base64String;
                                }
                            }

                            if (part.TryGetProperty("image_url", out var imageUrl))
                            {
                                if (imageUrl.TryGetProperty("url", out var urlProp))
                                {
                                    var urlString = urlProp.GetString();
                                    if (!string.IsNullOrEmpty(urlString) && urlString.Contains(","))
                                    {
                                        var base64String = urlString.Split(',')[1];
                                        Console.WriteLine($"Found image URL data, length: {base64String.Length}");
                                        return base64String;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine("No image data found in response structure");
            Console.WriteLine($"Full response: {responseContent.Substring(0, Math.Min(500, responseContent.Length))}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Gemini generation error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }
            return null;
        }
    }
 
}

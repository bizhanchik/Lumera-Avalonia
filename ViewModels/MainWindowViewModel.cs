using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lumera.Models;
using Lumera.Services;

namespace Lumera.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly OpenWeatherMapService? _weatherService;
    private readonly ChatGPTService? _chatGptService;
    private readonly GeminiImageService? _geminiService;

    [ObservableProperty]
    private string _cityName = "Astana";

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isLoadingForecast;

    [ObservableProperty]
    private bool _isLoadingOutfit;

    [ObservableProperty]
    private string _statusMessage = "Enter a city name to get started";

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private WeatherData? _currentWeather;

    [ObservableProperty]
    private ObservableCollection<DailyForecast> _dailyForecasts = new();

    [ObservableProperty]
    private string _outfitAdvice = string.Empty;

    [ObservableProperty]
    private Avalonia.Media.Imaging.Bitmap? _outfitImage;

    [ObservableProperty]
    private bool _hasOutfitData;

    public bool HasWeatherData => CurrentWeather != null;
    public bool HasForecastData => DailyForecasts.Count > 0;

    public MainWindowViewModel()
    {
        var weatherKey = Environment.GetEnvironmentVariable("OPENWEATHERMAP_API_KEY");
        var openaiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        var geminiKey = Environment.GetEnvironmentVariable("GOOGLE_GEMINI_API_KEY");

        if (!string.IsNullOrWhiteSpace(weatherKey))
        {
            _weatherService = new OpenWeatherMapService(weatherKey);
        }

        if (!string.IsNullOrWhiteSpace(openaiKey))
        {
            _chatGptService = new ChatGPTService(openaiKey);
        }

        if (!string.IsNullOrWhiteSpace(geminiKey))
        {
            _geminiService = new GeminiImageService(geminiKey);
        }

        if (_weatherService == null || _chatGptService == null || _geminiService == null)
        {
            StatusMessage = "⚠️ Please configure API keys in .env file";
            HasError = true;
        }
    }

    [RelayCommand]
    private async Task SearchWeatherAsync()
    {
        if (string.IsNullOrWhiteSpace(CityName))
        {
            StatusMessage = "Please enter a city name";
            HasError = true;
            return;
        }

        try
        {
            HasError = false;
            IsLoading = true;
            StatusMessage = $"Fetching weather for {CityName}...";

            CurrentWeather = null;
            DailyForecasts.Clear();
            OutfitAdvice = string.Empty;
            OutfitImage = null;
            HasOutfitData = false;

            var weather = await _weatherService.GetCurrentWeatherAsync(CityName);

            if (weather == null)
            {
                StatusMessage = $"Could not find weather data for '{CityName}'. Please check the city name.";
                HasError = true;
                return;
            }

            CurrentWeather = weather;
            OnPropertyChanged(nameof(HasWeatherData));
            StatusMessage = $"Weather loaded for {weather.CityName}";

            _ = LoadForecastAsync(CityName);

            _ = LoadOutfitRecommendationsAsync(weather);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            HasError = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadForecastAsync(string cityName)
    {
        if (_weatherService == null) return;

        try
        {
            IsLoadingForecast = true;
            var forecastResponse = await _weatherService.GetForecastAsync(cityName);

            if (forecastResponse != null)
            {
                var dailyList = _weatherService.GetDailyForecasts(forecastResponse, 5);

                DailyForecasts.Clear();
                foreach (var day in dailyList)
                {
                    DailyForecasts.Add(day);
                }

                OnPropertyChanged(nameof(HasForecastData));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Forecast error: {ex.Message}");
        }
        finally
        {
            IsLoadingForecast = false;
        }
    }

    private async Task LoadOutfitRecommendationsAsync(WeatherData weather)
    {
        if (_chatGptService == null || _geminiService == null) return;

        try
        {
            IsLoadingOutfit = true;
            StatusMessage = "Generating outfit recommendations...";

            var advice = await _chatGptService.GenerateOutfitAdviceAsync(weather);

            if (!string.IsNullOrWhiteSpace(advice))
            {
                OutfitAdvice = advice;
                HasOutfitData = true;
                StatusMessage = "Generating outfit image...";

                var image = await _geminiService.GenerateOutfitImageAsync(weather, advice);

                if (image != null)
                {
                    OutfitImage = image;
                    StatusMessage = "✓ Outfit recommendations ready!";
                }
                else
                {
                    StatusMessage = "✓ Outfit advice ready! (Image generation unavailable)";
                }
            }
            else
            {
                StatusMessage = "Could not generate outfit advice";
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Outfit recommendation error: {ex.Message}");
            StatusMessage = "Error generating outfit recommendations";
        }
        finally
        {
            IsLoadingOutfit = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await SearchWeatherAsync();
    }

    partial void OnCityNameChanged(string value)
    {
        SearchWeatherCommand.NotifyCanExecuteChanged();
    }
}

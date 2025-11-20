using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Lumera.Models;

/// <summary>
/// AI-generated outfit recommendation based on weather
/// </summary>
public partial class OutfitRecommendation : ObservableObject
{
    [ObservableProperty]
    private string _textAdvice = string.Empty;

    [ObservableProperty]
    private Bitmap? _outfitImage;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _error = string.Empty;

    public bool HasError => !string.IsNullOrWhiteSpace(Error);
    public bool HasImage => OutfitImage != null;
    public bool HasAdvice => !string.IsNullOrWhiteSpace(TextAdvice);
}

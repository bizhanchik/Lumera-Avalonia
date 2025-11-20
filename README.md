# Lumera ☀️

**AI-powered weather insights and outfit recommendations**

Lumera is a beautiful, modern Avalonia desktop application that combines real-time weather data with AI-generated outfit recommendations. Get weather updates and personalized fashion advice powered by ChatGPT and Gemini AI.

![Lumera](https://img.shields.io/badge/Avalonia-11.3.6-blue) ![.NET](https://img.shields.io/badge/.NET-8.0-purple) ![License](https://img.shields.io/badge/license-MIT-green)

## ✨ Features

- 🌤️ **Real-time Weather**: Current weather data from OpenWeatherMap API
- 📅 **5-Day Forecast**: Detailed weather predictions
- 🤖 **AI Outfit Recommendations**: ChatGPT generates personalized clothing advice
- 🎨 **Visual Outfit Guide**: Gemini AI creates outfit visualizations
- 🎯 **Modern UI**: Clean, minimalist design with smooth animations
- 🚀 **Fast & Responsive**: Built with Avalonia MVVM architecture

## 🎬 Demo

1. Enter any city name
2. Get instant weather data
3. Receive AI-powered outfit recommendations
4. View generated outfit visualization

## 🛠️ Tech Stack

- **Framework**: Avalonia UI 11.3.6
- **Architecture**: MVVM with CommunityToolkit.Mvvm
- **Language**: C# (.NET 8.0)
- **APIs**:
  - OpenWeatherMap (Weather data)
  - OpenAI ChatGPT (Text recommendations)
  - Google Gemini AI (Image generation)

## 📦 Installation

### Prerequisites

- .NET 8.0 SDK or higher
- API Keys for:
  - [OpenWeatherMap](https://openweathermap.org/api)
  - [OpenAI](https://platform.openai.com/api-keys)
  - [Google Gemini](https://makersuite.google.com/app/apikey)

### Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/lumera.git
   cd lumera
   ```

2. **Configure API Keys**

   Create a `.env` file in the project root:
   ```bash
   cp .env.example .env
   ```

   Edit `.env` and add your API keys:
   ```env
   OPENWEATHERMAP_API_KEY=your_openweathermap_key
   OPENAI_API_KEY=sk-proj-your_openai_key
   GOOGLE_GEMINI_API_KEY=your_gemini_key
   ```

3. **Restore dependencies**
   ```bash
   dotnet restore
   ```

4. **Build the project**
   ```bash
   dotnet build
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

## 🎨 Design

Lumera features a modern, minimalist design with:

- **Light Theme**: Clean white backgrounds with subtle shadows
- **Color Palette**: Professional blue accents (#3B82F6)
- **Typography**: Inter font family for readability
- **Animations**: Smooth transitions and hover effects
- **Responsive Layout**: Adapts to different window sizes

## 📁 Project Structure

```
Lumera/
├── Models/                 # Data models
│   ├── WeatherData.cs
│   ├── WeatherForecast.cs
│   └── OutfitRecommendation.cs
├── Services/               # API services
│   ├── OpenWeatherMapService.cs
│   ├── ChatGPTService.cs
│   └── GeminiImageService.cs
├── ViewModels/             # MVVM ViewModels
│   ├── ViewModelBase.cs
│   └── MainWindowViewModel.cs
├── Views/                  # UI Views
│   └── MainWindow.axaml
├── Helpers/                # Utility classes
│   └── EnvLoader.cs
└── App.axaml              # Global styles & resources
```

## 🔑 API Keys Guide

### OpenWeatherMap
1. Sign up at [openweathermap.org](https://openweathermap.org)
2. Navigate to API Keys section
3. Generate a free API key
4. Free tier: 60 calls/minute, 1,000,000 calls/month

### OpenAI ChatGPT
1. Create account at [platform.openai.com](https://platform.openai.com)
2. Go to API Keys
3. Create new secret key
4. Model used: `gpt-4o-mini` (cost-effective)

### Google Gemini
1. Visit [makersuite.google.com](https://makersuite.google.com)
2. Get API key
3. Enable Gemini API access
4. Free tier available

## 🚀 Usage

1. **Launch the app**
2. **Enter a city name** (e.g., London, Paris, Tokyo)
3. **Press Enter or click Search**
4. **View weather data** instantly
5. **Scroll down for AI recommendations**:
   - Text advice from ChatGPT
   - Visual outfit from Gemini AI

## 🎯 Features in Detail

### Weather Display
- Current temperature & "feels like"
- Weather description
- Humidity percentage
- Wind speed
- 5-day forecast cards

### AI Recommendations
- **ChatGPT Analysis**: Considers temperature, weather conditions, humidity, and wind
- **Personalized Advice**: Specific clothing items and layers
- **Gemini Visualization**: AI-generated outfit images

## 🐛 Troubleshooting

### API Keys Not Working
- Ensure `.env` file is in the project root (same level as Lumera.csproj)
- Check API keys are valid and active
- Verify no extra spaces in `.env` file

### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Weather Not Loading
- Check internet connection
- Verify OpenWeatherMap API key
- Ensure city name is correct

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [Avalonia UI](https://avaloniaui.net/) - Cross-platform UI framework
- [OpenWeatherMap](https://openweathermap.org/) - Weather data provider
- [OpenAI](https://openai.com/) - ChatGPT API
- [Google](https://ai.google.dev/) - Gemini AI
- [Inter Font](https://rsms.me/inter/) - Beautiful typeface

## 📧 Contact

Created by [@yourusername](https://github.com/yourusername)

---

**Made with ❤️ using Avalonia, OpenWeatherMap, ChatGPT & Gemini AI**

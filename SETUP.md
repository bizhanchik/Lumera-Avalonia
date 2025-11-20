# Lumera - Быстрый старт 🚀

## Шаг 1: Настройка API ключей

Создай файл `.env` в корне проекта с твоими API ключами:

```env
OPENWEATHERMAP_API_KEY=твой_ключ_openweathermap
OPENAI_API_KEY=sk-proj-твой_ключ_openai
GOOGLE_GEMINI_API_KEY=твой_ключ_gemini
```

### Где получить API ключи:

#### 1. OpenWeatherMap (БЕСПЛАТНО)
- Зайди на https://openweathermap.org/
- Зарегистрируйся (Sign Up)
- Перейди в API Keys
- Скопируй свой ключ
- **Бесплатный план**: 60 запросов/минуту, 1,000,000 запросов/месяц

#### 2. OpenAI ChatGPT
- Зайди на https://platform.openai.com/
- Войди или зарегистрируйся
- Перейди в API Keys (https://platform.openai.com/api-keys)
- Нажми "Create new secret key"
- Скопируй ключ (он начинается с `sk-proj-...`)
- **Используется модель**: `gpt-4o-mini` (самая дешевая)

#### 3. Google Gemini AI
- Зайди на https://makersuite.google.com/app/apikey
- Войди с Google аккаунтом
- Нажми "Create API Key"
- Скопируй ключ
- **Бесплатный план доступен**

## Шаг 2: Запуск приложения

### Вариант A: Запуск через dotnet run
```bash
cd /Users/bizhan/Documents/Avalonia/Lumera
dotnet run
```

### Вариант B: Сборка и запуск
```bash
dotnet build
dotnet run
```

### Вариант C: Релизная сборка
```bash
dotnet build -c Release
dotnet run -c Release
```

## Шаг 3: Использование

1. **Запусти приложение**
2. **Введи название города** (например: Moscow, London, Tokyo)
3. **Нажми Enter или кнопку Search**
4. **Подожди загрузку**:
   - Сначала загрузится текущая погода
   - Затем прогноз на 5 дней
   - Потом ChatGPT создаст рекомендации по одежде
   - И наконец Gemini сгенерирует изображение аутфита

## Возможные проблемы

### ❌ "Please configure API keys in .env file"
**Решение**: Убедись что файл `.env` создан в корне проекта и содержит все 3 ключа

### ❌ "Could not find weather data"
**Решение**:
- Проверь правильность написания города (на английском)
- Убедись что OpenWeatherMap API ключ валидный
- Проверь интернет соединение

### ❌ API ошибки
**Решение**:
- Проверь что API ключи правильно скопированы (без пробелов)
- Убедись что у тебя есть доступ к API (не закончились бесплатные лимиты)
- Для OpenAI: убедись что у тебя есть credits на аккаунте

### ❌ "Image generation unavailable"
**Решение**:
- Это нормально! Gemini Image API может быть недоступен
- Текстовые рекомендации от ChatGPT все равно будут работать
- Приложение продолжит работать без изображений

## Примеры городов для поиска

- **Россия**: Moscow, Saint Petersburg, Novosibirsk, Yekaterinburg
- **Мир**: London, Paris, Tokyo, New York, Dubai, Sydney

## Структура проекта

```
Lumera/
├── .env                    ← СОЗДАЙ ЭТОТ ФАЙЛ С API КЛЮЧАМИ
├── .env.example           ← Шаблон для .env
├── Models/                ← Модели данных
├── Services/              ← API сервисы
├── ViewModels/            ← Бизнес-логика
├── Views/                 ← UI интерфейс
└── Helpers/               ← Утилиты (EnvLoader)
```

## Полезные команды

```bash
# Очистить проект
dotnet clean

# Восстановить пакеты
dotnet restore

# Собрать проект
dotnet build

# Запустить проект
dotnet run

# Проверить версию .NET
dotnet --version

# Список установленных пакетов
dotnet list package
```

## Технологии

- **Avalonia UI 11.3.6** - кроссплатформенный UI фреймворк
- **CommunityToolkit.Mvvm 8.2.1** - MVVM helpers
- **.NET 8.0** - платформа
- **OpenWeatherMap API** - погодные данные
- **OpenAI ChatGPT API** - AI рекомендации
- **Google Gemini API** - генерация изображений

## Дополнительно

### Изменить город по умолчанию
Отредактируй `ViewModels/MainWindowViewModel.cs`, строка 19:
```csharp
private string _cityName = "London"; // Измени на свой город
```

### Изменить модель ChatGPT
Отредактируй `Services/ChatGPTService.cs`, строка 71:
```csharp
model = "gpt-4o-mini",  // Можно изменить на gpt-4 (дороже)
```

---

**Приятного использования! ☀️**

Если возникнут проблемы - проверь что все API ключи настроены правильно в `.env` файле.

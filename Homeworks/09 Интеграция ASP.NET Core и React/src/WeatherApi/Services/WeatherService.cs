using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WeatherApi.Models;

namespace WeatherApi.Services;

public sealed class WeatherService
{
    private const string ForecastPath =
        "forecast?latitude=55.7558&longitude=37.6173&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m&timezone=Europe%2FMoscow";

    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherResponse> GetCurrentAsync(CancellationToken cancellationToken)
    {
        var forecast = await _httpClient.GetFromJsonAsync<OpenMeteoResponse>(ForecastPath, cancellationToken);
        var current = forecast?.Current
            ?? throw new InvalidDataException("В ответе сервиса погоды отсутствуют текущие условия.");

        return new WeatherResponse(
            "Москва",
            current.TemperatureC,
            current.ApparentTemperatureC,
            current.RelativeHumidityPercent,
            current.WindSpeedKmh,
            DescribeWeatherCode(current.WeatherCode),
            DateTimeOffset.UtcNow);
    }

    private static string DescribeWeatherCode(int code) => code switch
    {
        0 => "Ясно",
        1 => "Преимущественно ясно",
        2 => "Переменная облачность",
        3 => "Пасмурно",
        45 or 48 => "Туман",
        51 or 53 or 55 or 56 or 57 => "Морось",
        61 or 63 or 65 or 66 or 67 => "Дождь",
        71 or 73 or 75 or 77 => "Снег",
        80 or 81 or 82 => "Ливень",
        85 or 86 => "Снегопад",
        95 or 96 or 99 => "Гроза",
        _ => "Погодные условия не определены"
    };

    private sealed class OpenMeteoResponse
    {
        [JsonPropertyName("current")]
        public CurrentWeather? Current { get; init; }
    }

    private sealed class CurrentWeather
    {
        [JsonPropertyName("temperature_2m")]
        public double TemperatureC { get; init; }

        [JsonPropertyName("apparent_temperature")]
        public double ApparentTemperatureC { get; init; }

        [JsonPropertyName("relative_humidity_2m")]
        public int RelativeHumidityPercent { get; init; }

        [JsonPropertyName("wind_speed_10m")]
        public double WindSpeedKmh { get; init; }

        [JsonPropertyName("weather_code")]
        public int WeatherCode { get; init; }
    }
}
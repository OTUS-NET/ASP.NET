namespace WeatherApi.Models;

public sealed record WeatherResponse(
    string City,
    double TemperatureC,
    double ApparentTemperatureC,
    int RelativeHumidityPercent,
    double WindSpeedKmh,
    string Condition,
    DateTimeOffset ObservedAt);
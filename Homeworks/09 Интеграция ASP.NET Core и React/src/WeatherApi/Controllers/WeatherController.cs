using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models;
using WeatherApi.Services;

namespace WeatherApi.Controllers;

[ApiController]
[Route("api/weather")]
public sealed class WeatherController : ControllerBase
{
    private readonly WeatherService _weatherService;
    private readonly ILogger<WeatherController> _logger;

    public WeatherController(WeatherService weatherService, ILogger<WeatherController> logger)
    {
        _weatherService = weatherService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType<WeatherResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<WeatherResponse>> Get(CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _weatherService.GetCurrentAsync(cancellationToken));
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or InvalidDataException)
        {
            _logger.LogWarning(exception, "Не удалось получить текущую погоду от внешнего сервиса.");

            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Сервис погоды временно недоступен.");
        }
    }
}
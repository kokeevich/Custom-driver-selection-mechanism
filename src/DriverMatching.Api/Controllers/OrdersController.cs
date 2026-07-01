using DriverMatching.Api.Models;
using DriverMatching.Api.Services;
using DriverMatching.Api.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DriverMatching.Api.Controllers;

/// <summary>
/// Подбор водителя на заказ.
/// </summary>
[ApiController]
[Route("api/orders")]
[Produces("application/json")]
public sealed class OrdersController : ControllerBase
{
    private readonly DriverMapService _mapService;
    private readonly MapSettings _mapSettings;

    public OrdersController(DriverMapService mapService, IOptions<MapSettings> mapSettings)
    {
        _mapService = mapService;
        _mapSettings = mapSettings.Value;
    }

    /// <summary>
    /// Подбор ближайшего водителя на заказ.
    /// </summary>
    /// <remarks>
    /// Алгоритм:
    /// 1. Проверяет, что координаты заказа в пределах карты.
    /// 2. Находит 5 ближайших водителей (BruteForceTopKHeap).
    /// 3. Выбирает одного случайным образом через randomnumberapi.com (или System.Random при ошибке API).
    /// 4. Возвращает данные водителя и маршрут до заказа.
    /// </remarks>
    [HttpPost("find-driver")]
    [ProducesResponseType(typeof(FindDriverResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FindDriver(
        [FromBody] FindDriverRequest request,
        CancellationToken cancellationToken)
    {
        if (request.X < 0 || request.X >= _mapSettings.N ||
            request.Y < 0 || request.Y >= _mapSettings.M)
        {
            return BadRequest("Координаты некорректны");
        }

        var result = await _mapService.FindDriverAsync(request.X, request.Y, cancellationToken);

        if (result.IsNoDrivers)
            return NotFound("Свободных водителей нет");

        return Ok(result.Response);
    }
}

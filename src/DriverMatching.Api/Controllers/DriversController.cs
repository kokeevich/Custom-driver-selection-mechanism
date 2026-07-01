using DriverMatching.Api.Models;
using DriverMatching.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DriverMatching.Api.Controllers;

/// <summary>
/// Управление позициями водителей на карте.
/// </summary>
[ApiController]
[Route("api/drivers")]
[Produces("application/json")]
public sealed class DriversController : ControllerBase
{
    private readonly DriverMapService _mapService;

    public DriversController(DriverMapService mapService)
    {
        _mapService = mapService;
    }

    /// <summary>
    /// Добавление или изменение координат водителя.
    /// </summary>
    /// <remarks>
    /// Возможные ответы:
    /// - 200 "Координаты успешно добавлены" / "Координаты успешно изменены"
    /// - 400 "Координаты некорректны" — координаты вне границ карты
    /// - 409 "Здесь уже находится другой водитель"
    /// </remarks>
    [HttpPost("position")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status409Conflict)]
    public IActionResult SetPosition([FromBody] SetDriverPositionRequest request)
    {
        var result = _mapService.SetDriverPosition(request.DriverId, request.X, request.Y);

        return result switch
        {
            SetPositionResult.OutOfBounds => BadRequest("Координаты некорректны"),
            SetPositionResult.CellOccupied => Conflict("Здесь уже находится другой водитель"),
            SetPositionResult.Added => Ok("Координаты успешно добавлены"),
            SetPositionResult.Updated => Ok("Координаты успешно изменены"),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
}

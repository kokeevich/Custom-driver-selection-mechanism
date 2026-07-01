namespace DriverMatching.Api.Models;

public sealed class FindDriverResponse
{
    /// <summary>Идентификатор выбранного водителя</summary>
    public int DriverId { get; init; }

    /// <summary>Координата X водителя</summary>
    public int DriverX { get; init; }

    /// <summary>Координата Y водителя</summary>
    public int DriverY { get; init; }

    /// <summary>Длина маршрута (манхэттенское расстояние)</summary>
    public int RouteLength { get; init; }

    /// <summary>Список координат маршрута от водителя до заказа</summary>
    public IReadOnlyList<RoutePoint> Route { get; init; } = Array.Empty<RoutePoint>();
}

public sealed class RoutePoint
{
    public int X { get; init; }
    public int Y { get; init; }
}

using DriverMatching.Api.Models;

namespace DriverMatching.Api.Services;

/// <summary>
/// Строит список координат маршрута от водителя до точки заказа.
/// Сначала движемся по оси X, затем по оси Y (манхэттенский маршрут).
/// </summary>
public static class RouteBuilder
{
    public static IReadOnlyList<RoutePoint> Build(int fromX, int fromY, int toX, int toY)
    {
        var route = new List<RoutePoint>();

        var x = fromX;
        var y = fromY;

        // Добавляем стартовую точку (позиция водителя)
        route.Add(new RoutePoint { X = x, Y = y });

        // Движение по X
        var stepX = toX > fromX ? 1 : -1;
        while (x != toX)
        {
            x += stepX;
            route.Add(new RoutePoint { X = x, Y = y });
        }

        // Движение по Y
        var stepY = toY > fromY ? 1 : -1;
        while (y != toY)
        {
            y += stepY;
            route.Add(new RoutePoint { X = x, Y = y });
        }

        return route;
    }
}

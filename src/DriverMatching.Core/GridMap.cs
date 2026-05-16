using DriverMatching.Core.Models;

namespace DriverMatching.Core;

public sealed class GridMap
{
    private readonly int _width;
    private readonly int _height;
    private readonly int?[,] _cells;
    private readonly Dictionary<int, DriverPosition> _drivers = new();

    public GridMap(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Размеры сетки должны быть положительными.");

        _width = width;
        _height = height;
        _cells = new int?[width, height];
    }

    public int Width => _width;
    public int Height => _height;
    public int DriverCount => _drivers.Count;

    public void SetDriverPosition(int driverId, int x, int y)
    {
        ValidateCoordinates(x, y);

        if (_drivers.TryGetValue(driverId, out var existing))
            _cells[existing.X, existing.Y] = null;
        else if (_cells[x, y] is not null)
            throw new InvalidOperationException($"Клетка ({x}, {y}) уже занята другим водителем.");

        if (_cells[x, y] is int occupantId && occupantId != driverId)
            throw new InvalidOperationException($"Клетка ({x}, {y}) уже занята водителем {occupantId}.");

        _cells[x, y] = driverId;
        _drivers[driverId] = new DriverPosition(driverId, x, y);
    }

    public bool RemoveDriver(int driverId)
    {
        if (!_drivers.TryGetValue(driverId, out var driver))
            return false;

        _cells[driver.X, driver.Y] = null;
        _drivers.Remove(driverId);
        return true;
    }

    public bool TryGetDriver(int driverId, out DriverPosition driver) =>
        _drivers.TryGetValue(driverId, out driver!);

    public IReadOnlyList<DriverPosition> GetAllDrivers() =>
        _drivers.Values.ToList();

    private void ValidateCoordinates(int x, int y)
    {
        if (x < 0 || x >= _width || y < 0 || y >= _height)
            throw new ArgumentOutOfRangeException(nameof(x), $"Координаты ({x}, {y}) вне сетки {_width}x{_height}.");
    }
}

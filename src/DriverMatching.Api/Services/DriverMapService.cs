using DriverMatching.Api.Models;
using DriverMatching.Api.Settings;
using DriverMatching.Core;
using DriverMatching.Core.Algorithms;
using DriverMatching.Core.Models;
using Microsoft.Extensions.Options;

namespace DriverMatching.Api.Services;

/// <summary>
/// Единственный источник истины о карте и водителях.
/// Все операции с GridMap проходят через этот сервис.
/// </summary>
public sealed class DriverMapService
{
    private readonly GridMap _map;
    private readonly INearestDriverFinder _finder;
    private readonly IRandomNumberService _randomNumberService;
    private readonly object _lock = new();

    public DriverMapService(
        IOptions<MapSettings> mapSettings,
        IRandomNumberService randomNumberService)
    {
        var s = mapSettings.Value;
        _map = new GridMap(s.N, s.M);
        _finder = new BruteForceTopKHeapFinder();
        _randomNumberService = randomNumberService;
    }

    // ── Установка / обновление координат водителя ─────────────────────────

    public SetPositionResult SetDriverPosition(int driverId, int x, int y)
    {
        lock (_lock)
        {
            // Проверка границ карты
            if (x < 0 || x >= _map.Width || y < 0 || y >= _map.Height)
            {
                // Если водитель уже был на карте — убираем его (координаты за пределами)
                _map.RemoveDriver(driverId);
                return SetPositionResult.OutOfBounds;
            }

            var isUpdate = _map.TryGetDriver(driverId, out _);

            // Проверяем, занята ли клетка другим водителем
            // (GridMap делает это сам, но нам нужен контроль над возвращаемым кодом)
            if (IsCellOccupiedByOther(x, y, driverId))
                return SetPositionResult.CellOccupied;

            _map.SetDriverPosition(driverId, x, y);
            return isUpdate ? SetPositionResult.Updated : SetPositionResult.Added;
        }
    }

    // ── Поиск водителя на заказ ───────────────────────────────────────────

    public async Task<FindDriverResult> FindDriverAsync(
        int orderX, int orderY,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<NearestDriverResult> candidates;

        lock (_lock)
        {
            if (_map.DriverCount == 0)
                return FindDriverResult.NoDrivers();

            candidates = _finder.FindNearest(_map, orderX, orderY, count: 5);
        }

        if (candidates.Count == 0)
            return FindDriverResult.NoDrivers();

        // Получаем случайный индекс через удалённый API (или .NET-fallback)
        var randomIndex = await _randomNumberService.GetRandomAsync(
            0, candidates.Count - 1, cancellationToken);

        var chosen = candidates[randomIndex];

        DriverPosition position;
        lock (_lock)
        {
            if (!_map.TryGetDriver(chosen.DriverId, out position))
                return FindDriverResult.NoDrivers(); // водитель пропал за время ожидания
        }

        var route = RouteBuilder.Build(position.X, position.Y, orderX, orderY);

        return FindDriverResult.Success(new FindDriverResponse
        {
            DriverId = chosen.DriverId,
            DriverX = position.X,
            DriverY = position.Y,
            RouteLength = chosen.Distance,
            Route = route
        });
    }

    // ── Вспомогательные ──────────────────────────────────────────────────

    private bool IsCellOccupiedByOther(int x, int y, int driverId)
    {
        // Перебираем всех водителей — GridMap не даёт прямого доступа по клетке,
        // поэтому используем внутренний список. Операция дешёвая: O(1) через словарь.
        // Реализуем через попытку SetDriverPosition в GridMap, которая кидает
        // InvalidOperationException при занятости. Но чтобы не полагаться на исключения
        // как поток управления — проверяем вручную через снимок позиций.
        foreach (var d in _map.GetAllDrivers())
        {
            if (d.X == x && d.Y == y && d.Id != driverId)
                return true;
        }
        return false;
    }
}

// ── Результаты операций ───────────────────────────────────────────────────

public enum SetPositionResult
{
    Added,
    Updated,
    OutOfBounds,
    CellOccupied
}

public sealed class FindDriverResult
{
    public bool IsSuccess { get; private init; }
    public bool IsNoDrivers { get; private init; }
    public FindDriverResponse? Response { get; private init; }

    public static FindDriverResult Success(FindDriverResponse response) =>
        new() { IsSuccess = true, Response = response };

    public static FindDriverResult NoDrivers() =>
        new() { IsNoDrivers = true };
}

using DriverMatching.Core.Models;

namespace DriverMatching.Core.Algorithms;

/// <summary>
/// Полный перебор всех водителей с сортировкой по дистанции.
/// </summary>
public sealed class BruteForceFullSortFinder : INearestDriverFinder
{
    public string Name => "BruteForceFullSort";

    public IReadOnlyList<NearestDriverResult> FindNearest(GridMap map, int orderX, int orderY, int count = 5)
    {
        var candidates = map.GetAllDrivers()
            .Select(d => new NearestDriverResult(
                d.Id,
                Distance.Manhattan(orderX, orderY, d.X, d.Y)))
            .ToList();

        return NearestDriverOrdering.SortAndTake(candidates, count);
    }
}

using DriverMatching.Core.Models;

namespace DriverMatching.Core.Algorithms;

/// <summary>
/// k ближайших соседей через KD-дерево (манхэттенская метрика).
/// </summary>
public sealed class KdTreeFinder : INearestDriverFinder
{
    public string Name => "KdTree";

    public IReadOnlyList<NearestDriverResult> FindNearest(GridMap map, int orderX, int orderY, int count = 5)
    {
        var drivers = map.GetAllDrivers();
        if (drivers.Count == 0)
            return Array.Empty<NearestDriverResult>();

        var root = BuildTree(drivers, depth: 0);
        var best = new List<NearestDriverResult>(count);

        Search(root, orderX, orderY, count, best);

        return NearestDriverOrdering.SortAndTake(best, count);
    }

    private static KdNode? BuildTree(IReadOnlyList<DriverPosition> points, int depth)
    {
        if (points.Count == 0)
            return null;

        var axis = depth % 2;
        var sorted = points
            .OrderBy(p => axis == 0 ? p.X : p.Y)
            .ThenBy(p => p.Id)
            .ToList();

        var median = sorted.Count / 2;
        return new KdNode(
            sorted[median],
            BuildTree(sorted.Take(median).ToList(), depth + 1),
            BuildTree(sorted.Skip(median + 1).ToList(), depth + 1),
            axis);
    }

    private static void Search(KdNode? node, int orderX, int orderY, int count, List<NearestDriverResult> best)
    {
        if (node is null)
            return;

        AddCandidate(best, node.Driver, orderX, orderY, count);

        var queryCoord = node.Axis == 0 ? orderX : orderY;
        var pivotCoord = node.Axis == 0 ? node.Driver.X : node.Driver.Y;
        var diff = queryCoord - pivotCoord;

        var primary = diff <= 0 ? node.Left : node.Right;
        var secondary = diff <= 0 ? node.Right : node.Left;

        Search(primary, orderX, orderY, count, best);

        var worstDistance = GetWorstDistance(best);
        if (best.Count < count || Math.Abs(diff) <= worstDistance)
            Search(secondary, orderX, orderY, count, best);
    }

    private static void AddCandidate(
        List<NearestDriverResult> best,
        DriverPosition driver,
        int orderX,
        int orderY,
        int count)
    {
        var candidate = new NearestDriverResult(
            driver.Id,
            Distance.Manhattan(orderX, orderY, driver.X, driver.Y));

        if (best.Count < count)
        {
            best.Add(candidate);
            return;
        }

        var worstIndex = 0;
        for (var i = 1; i < best.Count; i++)
        {
            if (CompareDesc(best[i], best[worstIndex]) < 0)
                worstIndex = i;
        }

        if (CompareDesc(candidate, best[worstIndex]) > 0)
            best[worstIndex] = candidate;
    }

    private static int CompareDesc(NearestDriverResult a, NearestDriverResult b)
    {
        var distanceCompare = b.Distance.CompareTo(a.Distance);
        return distanceCompare != 0 ? distanceCompare : b.DriverId.CompareTo(a.DriverId);
    }

    private static int GetWorstDistance(List<NearestDriverResult> best)
    {
        if (best.Count == 0)
            return int.MaxValue;

        var worst = best[0];
        foreach (var item in best)
        {
            if (CompareDesc(item, worst) < 0)
                worst = item;
        }

        return worst.Distance;
    }

    private sealed class KdNode(DriverPosition driver, KdNode? left, KdNode? right, int axis)
    {
        public DriverPosition Driver { get; } = driver;
        public KdNode? Left { get; } = left;
        public KdNode? Right { get; } = right;
        public int Axis { get; } = axis;
    }
}

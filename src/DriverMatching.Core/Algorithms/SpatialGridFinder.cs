using DriverMatching.Core.Models;

namespace DriverMatching.Core.Algorithms;

/// <summary>
/// Пространственная сетка: водители группируются по блокам, поиск расширяется кольцами блоков.
/// </summary>
public sealed class SpatialGridFinder : INearestDriverFinder
{
    private readonly int _blockSize;

    public SpatialGridFinder(int blockSize = 10)
    {
        if (blockSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(blockSize));

        _blockSize = blockSize;
    }

    public string Name => "SpatialGrid";

    public IReadOnlyList<NearestDriverResult> FindNearest(GridMap map, int orderX, int orderY, int count = 5)
    {
        var drivers = map.GetAllDrivers();
        if (drivers.Count == 0)
            return Array.Empty<NearestDriverResult>();

        var buckets = new Dictionary<(int Bx, int By), List<DriverPosition>>();
        foreach (var driver in drivers)
        {
            var key = GetBlock(driver.X, driver.Y);
            if (!buckets.TryGetValue(key, out var list))
            {
                list = new List<DriverPosition>();
                buckets[key] = list;
            }

            list.Add(driver);
        }

        var orderBlock = GetBlock(orderX, orderY);
        var collected = new List<NearestDriverResult>();
        var visitedBlocks = new HashSet<(int Bx, int By)>();
        var radius = 0;
        var maxRadius = Math.Max(
            (map.Width + _blockSize - 1) / _blockSize,
            (map.Height + _blockSize - 1) / _blockSize) + 1;

        while (radius <= maxRadius)
        {
            foreach (var block in EnumerateRing(orderBlock, radius))
            {
                if (!visitedBlocks.Add(block) || !buckets.TryGetValue(block, out var bucketDrivers))
                    continue;

                foreach (var driver in bucketDrivers)
                {
                    collected.Add(new NearestDriverResult(
                        driver.Id,
                        Distance.Manhattan(orderX, orderY, driver.X, driver.Y)));
                }
            }

            if (collected.Count >= count)
            {
                var top = NearestDriverOrdering.SortAndTake(collected, count);
                var boundary = MinDistanceToRing(orderX, orderY, radius + 1);
                if (top[^1].Distance <= boundary)
                    return top;
            }

            radius++;
        }

        return NearestDriverOrdering.SortAndTake(collected, count);
    }

    private (int Bx, int By) GetBlock(int x, int y) =>
        (x / _blockSize, y / _blockSize);

    private static IEnumerable<(int Bx, int By)> EnumerateRing((int Bx, int By) center, int radius)
    {
        if (radius == 0)
        {
            yield return center;
            yield break;
        }

        for (var dx = -radius; dx <= radius; dx++)
        {
            yield return (center.Bx + dx, center.By - radius);
            yield return (center.Bx + dx, center.By + radius);
        }

        for (var dy = -radius + 1; dy <= radius - 1; dy++)
        {
            yield return (center.Bx - radius, center.By + dy);
            yield return (center.Bx + radius, center.By + dy);
        }
    }

    private int MinDistanceToRing(int orderX, int orderY, int ringRadius)
    {
        var orderBlock = GetBlock(orderX, orderY);
        var minDistance = int.MaxValue;

        foreach (var block in EnumerateRing(orderBlock, ringRadius))
        {
            var distance = MinDistanceToBlock(orderX, orderY, block);
            if (distance < minDistance)
                minDistance = distance;
        }

        return minDistance == int.MaxValue ? int.MaxValue : minDistance;
    }

    private int MinDistanceToBlock(int orderX, int orderY, (int Bx, int By) block)
    {
        var xMin = block.Bx * _blockSize;
        var yMin = block.By * _blockSize;
        var xMax = xMin + _blockSize - 1;
        var yMax = yMin + _blockSize - 1;

        var dx = orderX < xMin ? xMin - orderX : orderX > xMax ? orderX - xMax : 0;
        var dy = orderY < yMin ? yMin - orderY : orderY > yMax ? orderY - yMax : 0;
        return dx + dy;
    }
}

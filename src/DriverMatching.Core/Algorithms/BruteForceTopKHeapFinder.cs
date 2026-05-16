using DriverMatching.Core.Models;

namespace DriverMatching.Core.Algorithms;

/// <summary>
/// Перебор с поддержкой top-K через max-heap фиксированного размера.
/// </summary>
public sealed class BruteForceTopKHeapFinder : INearestDriverFinder
{
    public string Name => "BruteForceTopKHeap";

    public IReadOnlyList<NearestDriverResult> FindNearest(GridMap map, int orderX, int orderY, int count = 5)
    {
        var heap = new PriorityQueue<NearestDriverResult, (int Distance, int DriverId)>();

        foreach (var driver in map.GetAllDrivers())
        {
            var distance = Distance.Manhattan(orderX, orderY, driver.X, driver.Y);
            var result = new NearestDriverResult(driver.Id, distance);
            var priority = (-distance, -driver.Id);

            if (heap.Count < count)
            {
                heap.Enqueue(result, priority);
                continue;
            }

            heap.TryPeek(out _, out var worstPriority);
            if (priority.CompareTo(worstPriority) > 0)
            {
                heap.Dequeue();
                heap.Enqueue(result, priority);
            }
        }

        var results = new List<NearestDriverResult>(heap.Count);
        while (heap.Count > 0)
            results.Add(heap.Dequeue());

        return NearestDriverOrdering.SortAndTake(results, count);
    }
}

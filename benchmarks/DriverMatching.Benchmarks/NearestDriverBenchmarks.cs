using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using DriverMatching.Core;
using DriverMatching.Core.Algorithms;

namespace DriverMatching.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(warmupCount: 2, iterationCount: 5)]
public class NearestDriverBenchmarks
{
    private GridMap _map = null!;
    private BruteForceFullSortFinder _bruteForceFullSort = null!;
    private BruteForceTopKHeapFinder _bruteForceTopKHeap = null!;
    private SpatialGridFinder _spatialGrid = null!;
    private KdTreeFinder _kdTree = null!;

    [Params(1_000, 10_000)]
    public int DriverCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        const int width = 1000;
        const int height = 1000;
        _map = new GridMap(width, height);
        _bruteForceFullSort = new BruteForceFullSortFinder();
        _bruteForceTopKHeap = new BruteForceTopKHeapFinder();
        _spatialGrid = new SpatialGridFinder(blockSize: 20);
        _kdTree = new KdTreeFinder();

        var random = new Random(42);
        var used = new HashSet<(int X, int Y)>();

        for (var id = 1; id <= DriverCount; id++)
        {
            int x;
            int y;
            do
            {
                x = random.Next(width);
                y = random.Next(height);
            } while (!used.Add((x, y)));

            _map.SetDriverPosition(id, x, y);
        }
    }

    [Benchmark(Baseline = true)]
    public void BruteForceFullSort() =>
        _bruteForceFullSort.FindNearest(_map, 500, 500);

    [Benchmark]
    public void BruteForceTopKHeap() =>
        _bruteForceTopKHeap.FindNearest(_map, 500, 500);

    [Benchmark]
    public void SpatialGrid() =>
        _spatialGrid.FindNearest(_map, 500, 500);

    [Benchmark]
    public void KdTree() =>
        _kdTree.FindNearest(_map, 500, 500);
}

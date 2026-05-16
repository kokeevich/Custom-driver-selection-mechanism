using DriverMatching.Core;
using DriverMatching.Core.Algorithms;
using DriverMatching.Core.Models;

namespace DriverMatching.Tests;

[TestFixture]
public class NearestDriverFinderTests
{
    private static IEnumerable<INearestDriverFinder> AllFinders() =>
    [
        new BruteForceFullSortFinder(),
        new BruteForceTopKHeapFinder(),
        new SpatialGridFinder(blockSize: 3),
        new KdTreeFinder()
    ];

    [TestCaseSource(nameof(AllFinders))]
    public void FindNearest_ReturnsEmpty_WhenNoDrivers(INearestDriverFinder finder)
    {
        var map = new GridMap(20, 20);

        var result = finder.FindNearest(map, 5, 5);

        Assert.That(result, Is.Empty);
    }

    [TestCaseSource(nameof(AllFinders))]
    public void FindNearest_ReturnsAllDrivers_WhenLessThanFive(INearestDriverFinder finder)
    {
        var map = CreateMapWithDrivers(
            (1, 0, 0),
            (2, 4, 4),
            (3, 9, 9));

        var result = finder.FindNearest(map, 5, 5);

        Assert.That(result, Has.Count.EqualTo(3));
        Assert.That(result.Select(r => r.DriverId), Is.EquivalentTo(new[] { 1, 2, 3 }));
    }

    [TestCaseSource(nameof(AllFinders))]
    public void FindNearest_ReturnsFiveClosestByManhattanDistance(INearestDriverFinder finder)
    {
        var map = CreateMapWithDrivers(
            (1, 5, 5),
            (2, 5, 6),
            (3, 6, 5),
            (4, 7, 5),
            (5, 8, 5),
            (6, 20, 20),
            (7, 0, 0));

        var result = finder.FindNearest(map, 5, 5);

        Assert.That(result, Has.Count.EqualTo(5));
        Assert.That(result.Select(r => r.DriverId), Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
        Assert.That(result.Select(r => r.Distance), Is.EqualTo(new[] { 0, 1, 1, 2, 3 }));
    }

    [TestCaseSource(nameof(AllFinders))]
    public void FindNearest_UsesDriverIdAsTieBreaker(INearestDriverFinder finder)
    {
        var map = CreateMapWithDrivers(
            (10, 3, 5),
            (5, 7, 5),
            (7, 5, 3),
            (3, 5, 7),
            (8, 4, 4),
            (1, 6, 6),
            (99, 0, 0));

        var result = finder.FindNearest(map, 5, 5, count: 5);

        Assert.That(result.Select(r => r.DriverId), Is.EqualTo(new[] { 1, 3, 5, 7, 8 }));
        Assert.That(result.All(r => r.Distance == 2), Is.True);
    }

    [Test]
    public void AllAlgorithms_ReturnSameResult_OnRandomLikeLayout()
    {
        var map = CreateMapWithDrivers(
            (11, 12, 8),
            (22, 14, 8),
            (33, 10, 11),
            (44, 18, 2),
            (55, 3, 17),
            (66, 25, 25),
            (77, 1, 1),
            (88, 19, 19),
            (99, 7, 7));

        var expected = new BruteForceFullSortFinder().FindNearest(map, 13, 9);

        foreach (var finder in AllFinders())
        {
            var actual = finder.FindNearest(map, 13, 9);
            Assert.That(actual, Is.EqualTo(expected), $"Алгоритм {finder.Name} вернул другой результат.");
        }
    }

    [TestCaseSource(nameof(AllFinders))]
    public void FindNearest_IgnoresRemovedDrivers(INearestDriverFinder finder)
    {
        var map = CreateMapWithDrivers(
            (1, 1, 1),
            (2, 2, 2),
            (3, 3, 3),
            (4, 4, 4),
            (5, 5, 5),
            (6, 6, 6));

        map.RemoveDriver(1);
        map.RemoveDriver(2);

        var result = finder.FindNearest(map, 5, 5);

        Assert.That(result.Select(r => r.DriverId), Is.EqualTo(new[] { 5, 4, 6, 3 }));
    }

    private static GridMap CreateMapWithDrivers(params (int Id, int X, int Y)[] drivers)
    {
        var map = new GridMap(100, 100);
        foreach (var (id, x, y) in drivers)
            map.SetDriverPosition(id, x, y);

        return map;
    }
}

using DriverMatching.Core;

namespace DriverMatching.Tests;

[TestFixture]
public class GridMapTests
{
    [Test]
    public void SetDriverPosition_AddsDriverToEmptyCell()
    {
        var map = new GridMap(10, 10);

        map.SetDriverPosition(1, 3, 4);

        Assert.That(map.TryGetDriver(1, out var driver), Is.True);
        Assert.That(driver.X, Is.EqualTo(3));
        Assert.That(driver.Y, Is.EqualTo(4));
        Assert.That(map.DriverCount, Is.EqualTo(1));
    }

    [Test]
    public void SetDriverPosition_UpdatesExistingDriver()
    {
        var map = new GridMap(10, 10);
        map.SetDriverPosition(1, 1, 1);

        map.SetDriverPosition(1, 5, 6);

        Assert.That(map.TryGetDriver(1, out var driver), Is.True);
        Assert.That(driver.X, Is.EqualTo(5));
        Assert.That(driver.Y, Is.EqualTo(6));
        Assert.That(map.DriverCount, Is.EqualTo(1));
    }

    [Test]
    public void SetDriverPosition_ThrowsWhenCellOccupiedByAnotherDriver()
    {
        var map = new GridMap(10, 10);
        map.SetDriverPosition(1, 2, 2);

        Assert.Throws<InvalidOperationException>(() => map.SetDriverPosition(2, 2, 2));
    }

    [Test]
    public void SetDriverPosition_ThrowsWhenCoordinatesOutOfBounds()
    {
        var map = new GridMap(5, 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => map.SetDriverPosition(1, -1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => map.SetDriverPosition(1, 5, 0));
    }

    [Test]
    public void RemoveDriver_RemovesDriverFromMap()
    {
        var map = new GridMap(10, 10);
        map.SetDriverPosition(7, 1, 1);

        Assert.That(map.RemoveDriver(7), Is.True);
        Assert.That(map.TryGetDriver(7, out _), Is.False);
        Assert.That(map.DriverCount, Is.EqualTo(0));
    }
}

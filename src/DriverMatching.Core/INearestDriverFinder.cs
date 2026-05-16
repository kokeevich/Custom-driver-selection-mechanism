using DriverMatching.Core.Models;

namespace DriverMatching.Core;

public interface INearestDriverFinder
{
    string Name { get; }

    IReadOnlyList<NearestDriverResult> FindNearest(GridMap map, int orderX, int orderY, int count = 5);
}

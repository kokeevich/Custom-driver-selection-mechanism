using DriverMatching.Core.Models;

namespace DriverMatching.Core;

internal static class NearestDriverOrdering
{
    public static List<NearestDriverResult> SortAndTake(
        IEnumerable<NearestDriverResult> candidates,
        int count)
    {
        return candidates
            .OrderBy(r => r.Distance)
            .ThenBy(r => r.DriverId)
            .Take(count)
            .ToList();
    }
}

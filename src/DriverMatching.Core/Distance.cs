namespace DriverMatching.Core;

public static class Distance
{
    public static int Manhattan(int x1, int y1, int x2, int y2) =>
        Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
}

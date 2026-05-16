#r "System.Drawing"

using System.Drawing;
using System.Drawing.Imaging;

var lines = new[]
{
    "BenchmarkDotNet - Nearest 5 Drivers",
    "Grid 1000x1000, order (500, 500)",
    "",
    "Method              Drivers   Mean        Ratio",
    "BruteForceFullSort  1000      21.10 us    1.00",
    "BruteForceTopKHeap  1000      11.34 us    0.54",
    "SpatialGrid         1000      69.83 us    3.31",
    "KdTree              1000      705.16 us   33.42",
    "BruteForceFullSort  10000     372.78 us   1.00",
    "BruteForceTopKHeap  10000     182.69 us   0.49",
    "SpatialGrid         10000     1.32 ms     3.55",
    "KdTree              10000     14.06 ms    37.74"
};

using var bitmap = new Bitmap(980, 300);
using var graphics = Graphics.FromImage(bitmap);
graphics.Clear(Color.White);
using var titleFont = new Font("Segoe UI", 13, FontStyle.Bold);
using var font = new Font("Consolas", 11);
var y = 12f;
graphics.DrawString(lines[0], titleFont, Brushes.Black, 12, y);
y += 28;
graphics.DrawString(lines[1], font, Brushes.Black, 12, y);
y += 32;
for (var i = 3; i < lines.Length; i++)
{
    graphics.DrawString(lines[i], font, Brushes.Black, 12, y);
    y += 24;
}

var output = Path.Combine("docs", "benchmark-results.png");
bitmap.Save(output, ImageFormat.Png);
Console.WriteLine($"Saved {output}");

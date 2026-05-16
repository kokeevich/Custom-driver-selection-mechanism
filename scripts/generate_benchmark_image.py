from pathlib import Path

try:
    from PIL import Image, ImageDraw, ImageFont
except ImportError:
    import subprocess
    import sys

    subprocess.check_call([sys.executable, "-m", "pip", "install", "pillow", "-q"])
    from PIL import Image, ImageDraw, ImageFont

lines = [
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
    "KdTree              10000     14.06 ms    37.74",
]

output = Path(__file__).resolve().parents[1] / "docs" / "benchmark-results.png"
img = Image.new("RGB", (980, 300), "white")
draw = ImageDraw.Draw(img)
font = ImageFont.load_default()
title_font = font

y = 12
draw.text((12, y), lines[0], fill="black", font=title_font)
y += 24
for line in lines[1:]:
    draw.text((12, y), line, fill="black", font=font)
    y += 22

output.parent.mkdir(parents=True, exist_ok=True)
img.save(output)
print(f"Saved {output}")

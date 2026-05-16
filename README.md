# Механизм подбора водителя на заказ

**Репозиторий:** https://github.com/kokeevich/Custom-driver-selection-mechanism

Решение на **C# / .NET 8**: поиск **5 ближайших водителей** к точке заказа на прямоугольной сетке `N×M`. В каждой клетке — не более одного водителя. Расстояние — **манхэттенское**: `|x₁−x₂| + |y₁−y₂|`.

## Соответствие заданию

| Требование | Реализация |
|------------|------------|
| Сетка N×M, координаты 0 ≤ X < N, 0 ≤ Y < M | `GridMap` |
| Уникальный ID водителя, добавление/изменение позиции | `GridMap.SetDriverPosition` |
| Не менее 3 алгоритмов поиска 5 ближайших | 4 алгоритма в `Algorithms/` |
| Сравнение производительности (Benchmark) | `DriverMatching.Benchmarks` |
| Скриншот результатов в README | `docs/benchmark-results.png` |
| Покрытие тестами (NUnit) | `DriverMatching.Tests` (26 тестов) |

## Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

Проверка:

```bash
dotnet --version
```

## Быстрый старт

```bash
git clone https://github.com/kokeevich/Custom-driver-selection-mechanism.git
cd Custom-driver-selection-mechanism
dotnet restore
dotnet build
dotnet test
```

Ожидаемый результат тестов: **26 пройдено, 0 провалено**.

## Структура решения

```
DriverMatching.sln
├── src/DriverMatching.Core/          # Сетка, модели, алгоритмы
├── tests/DriverMatching.Tests/       # NUnit-тесты
└── benchmarks/DriverMatching.Benchmarks/  # BenchmarkDotNet
```

## Алгоритмы

Все реализуют `INearestDriverFinder` и возвращают одинаковый результат (проверяется тестом `AllAlgorithms_ReturnSameResult`).

| Алгоритм | Файл | Идея |
|----------|------|------|
| **BruteForceFullSort** | `BruteForceFullSortFinder.cs` | Полный перебор + сортировка |
| **BruteForceTopKHeap** | `BruteForceTopKHeapFinder.cs` | Перебор + top-5 через heap |
| **SpatialGrid** | `SpatialGridFinder.cs` | Пространственная сетка блоков |
| **KdTree** | `KdTreeFinder.cs` | KD-дерево, манхэттенская метрика |

## Пример использования API

```csharp
using DriverMatching.Core;
using DriverMatching.Core.Algorithms;

var map = new GridMap(width: 100, height: 100);
map.SetDriverPosition(driverId: 42, x: 10, y: 20);

INearestDriverFinder finder = new BruteForceTopKHeapFinder();
var nearest = finder.FindNearest(map, orderX: 15, orderY: 18, count: 5);

foreach (var driver in nearest)
    Console.WriteLine($"Водитель #{driver.DriverId}, дистанция: {driver.Distance}");
```

## Запуск бенчмарков

```bash
dotnet run -c Release --project benchmarks/DriverMatching.Benchmarks
```

> Запуск занимает около **1–2 минут**. Используйте конфигурацию **Release** — в Debug результаты некорректны.

В конце в консоли появится таблица **Summary** с колонками `Mean` (время одного поиска) и `Ratio` (отношение к baseline).

Сохранить вывод в файл:

```bash
dotnet run -c Release --project benchmarks/DriverMatching.Benchmarks > docs/my-benchmark-run.txt
```

## Результаты BenchmarkDotNet

Условия: сетка **1000×1000**, заказ в `(500, 500)`, случайное размещение водителей.

![Результаты BenchmarkDotNet](docs/benchmark-results.png)

| Алгоритм | 1000 водителей | Ratio | 10000 водителей | Ratio |
|----------|----------------|-------|-----------------|-------|
| BruteForceFullSort (baseline) | 21.10 µs | 1.00 | 372.78 µs | 1.00 |
| BruteForceTopKHeap | 11.34 µs | 0.54 | 182.69 µs | 0.49 |
| SpatialGrid | 69.83 µs | 3.31 | 1.32 ms | 3.55 |
| KdTree | 705.16 µs | 33.42 | 14.06 ms | 37.74 |

**Вывод:** быстрее всего **BruteForceTopKHeap** — не сортирует весь список. **SpatialGrid** и **KdTree** пересобирают индекс на каждый запрос; при кэшировании между запросами они могут быть выгоднее на больших картах.

## Тесты

```bash
dotnet test --verbosity normal
```

Покрыто: `GridMap`, корректность top-5 для каждого алгоритма, согласованность результатов, разрешение ничьих по `DriverId`.

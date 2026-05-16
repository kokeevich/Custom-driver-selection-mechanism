# Подбор водителя на заказ

Консольное решение на C# для поиска **5 ближайших водителей** к точке заказа на прямоугольной сетке `N×M`. В каждой клетке может находиться не более одного водителя. Расстояние — **манхэттенское**: `|x₁−x₂| + |y₁−y₂|`.

## Структура решения

| Проект | Назначение |
|--------|------------|
| `src/DriverMatching.Core` | Сетка `GridMap`, модели, 4 алгоритма поиска |
| `tests/DriverMatching.Tests` | NUnit-тесты |
| `benchmarks/DriverMatching.Benchmarks` | Сравнение производительности (BenchmarkDotNet) |

## Алгоритмы

1. **BruteForceFullSort** — полный перебор водителей и сортировка по дистанции.
2. **BruteForceTopKHeap** — перебор с поддержкой top-5 через max-heap фиксированного размера.
3. **SpatialGrid** — пространственная сетка блоков с расширением по кольцам и ранним выходом.
4. **KdTree** — KD-дерево с отсечением ветвей для манхэттенской метрики.

Все алгоритмы реализуют интерфейс `INearestDriverFinder` и возвращают одинаковый результат (проверяется тестами).

## API

```csharp
var map = new GridMap(width: 100, height: 100);
map.SetDriverPosition(driverId: 42, x: 10, y: 20);

var finder = new BruteForceTopKHeapFinder();
var nearest = finder.FindNearest(map, orderX: 15, orderY: 18, count: 5);
```

## Запуск

```bash
dotnet test
dotnet run -c Release --project benchmarks/DriverMatching.Benchmarks
```

## Результаты BenchmarkDotNet

Условия: сетка **1000×1000**, заказ в `(500, 500)`, случайное размещение водителей без коллизий.

![Результаты BenchmarkDotNet](docs/benchmark-results.png)

| Алгоритм | 1000 водителей | Ratio | 10000 водителей | Ratio |
|----------|----------------|-------|-----------------|-------|
| BruteForceFullSort (baseline) | 21.10 µs | 1.00 | 372.78 µs | 1.00 |
| BruteForceTopKHeap | 11.34 µs | 0.54 | 182.69 µs | 0.49 |
| SpatialGrid | 69.83 µs | 3.31 | 1.32 ms | 3.55 |
| KdTree | 705.16 µs | 33.42 | 14.06 ms | 37.74 |

> **Вывод:** при текущей реализации (пересборка индекса на каждый запрос) быстрее всего **BruteForceTopKHeap** — он не сортирует весь список, а удерживает только top-5. **SpatialGrid** и **KdTree** выгодны при кэшировании структуры между запросами; в бенчмарке они пересоздаются заново, поэтому проигрывают полному перебору.

Полный лог: [docs/benchmark-results.txt](docs/benchmark-results.txt)

## Тесты

```bash
dotnet test --verbosity normal
```

Покрыты: операции `GridMap`, корректность top-5 для каждого алгоритма, совпадение результатов между алгоритмами, разрешение ничьих по `DriverId`.

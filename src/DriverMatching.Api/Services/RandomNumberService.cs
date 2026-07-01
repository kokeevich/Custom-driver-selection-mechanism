using System.Text.Json;

namespace DriverMatching.Api.Services;

/// <summary>
/// Получает случайное число через http://www.randomnumberapi.com.
/// При недоступности API переключается на System.Random.
/// </summary>
public sealed class RandomNumberService : IRandomNumberService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RandomNumberService> _logger;

    public RandomNumberService(HttpClient httpClient, ILogger<RandomNumberService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<int> GetRandomAsync(int min, int max, CancellationToken cancellationToken = default)
    {
        // randomnumberapi.com возвращает JSON-массив: [42]
        var url = $"https://www.randomnumberapi.com/api/v1.0/random?min={min}&max={max}&count=1";

        try
        {
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var numbers = JsonSerializer.Deserialize<int[]>(json);

            if (numbers is { Length: > 0 })
                return numbers[0];

            throw new InvalidOperationException("Удалённый API вернул пустой массив.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Не удалось получить случайное число от удалённого API. Используется System.Random.");
            return Random.Shared.Next(min, max + 1);
        }
    }
}

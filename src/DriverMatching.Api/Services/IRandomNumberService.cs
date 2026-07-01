namespace DriverMatching.Api.Services;

public interface IRandomNumberService
{
    /// <summary>
    /// Возвращает случайное число в диапазоне [min, max] (включительно).
    /// </summary>
    Task<int> GetRandomAsync(int min, int max, CancellationToken cancellationToken = default);
}

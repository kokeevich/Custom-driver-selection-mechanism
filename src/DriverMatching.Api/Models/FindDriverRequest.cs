using System.ComponentModel.DataAnnotations;

namespace DriverMatching.Api.Models;

public sealed class FindDriverRequest
{
    /// <summary>Идентификатор заказа</summary>
    [Required]
    public int OrderId { get; init; }

    /// <summary>Координата X заказа</summary>
    [Required]
    public int X { get; init; }

    /// <summary>Координата Y заказа</summary>
    [Required]
    public int Y { get; init; }
}

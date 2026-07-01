using System.ComponentModel.DataAnnotations;

namespace DriverMatching.Api.Models;

public sealed class SetDriverPositionRequest
{
    /// <summary>Идентификатор водителя</summary>
    [Required]
    public int DriverId { get; init; }

    /// <summary>Координата X</summary>
    [Required]
    public int X { get; init; }

    /// <summary>Координата Y</summary>
    [Required]
    public int Y { get; init; }
}

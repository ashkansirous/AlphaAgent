using System.ComponentModel.DataAnnotations;

namespace AlphaAgent.Contracts.Portfolios;

public sealed record UpdateHoldingRequest
{
    [Required]
    [Range(0.000001, double.MaxValue)]
    public decimal? Quantity { get; init; }
}

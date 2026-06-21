using System.ComponentModel.DataAnnotations;

namespace AlphaAgent.Contracts.Portfolios;

public sealed record AddHoldingRequest
{
    [Required]
    public string? Ticker { get; init; }

    [Required]
    [Range(0.000001, double.MaxValue)]
    public decimal? Quantity { get; init; }
}

using System.ComponentModel.DataAnnotations;
using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Contracts.Portfolios;

// Nullable + [Required] so a missing field fails validation (400) instead of
// silently defaulting.
public sealed record CreatePortfolioRequest
{
    [Required]
    public string? Name { get; init; }

    [Required]
    public StrategyType? Strategy { get; init; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal? StartingCash { get; init; }
}

using AlphaAgent.Domain.Common;
using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Domain.Portfolios;

// The deterministic parameter set behind a portfolio's chosen strategy plus the
// user's starting cash. Position-sizing slices (6+) read these fixed fractions;
// slice 1 only needs the type and starting cash, but the presets live here so
// the deterministic story is captured at the domain level from the start.
public sealed class StrategyConfig : ValueObject
{
    private StrategyConfig(StrategyType type, decimal startingCash, decimal maxPositionFraction)
    {
        Type = type;
        StartingCash = startingCash;
        MaxPositionFraction = maxPositionFraction;
    }

    public StrategyType Type { get; }

    public decimal StartingCash { get; }

    // Largest fraction of starting cash a single position may consume.
    public decimal MaxPositionFraction { get; }

    public static StrategyConfig Create(StrategyType type, decimal startingCash)
    {
        if (startingCash <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(startingCash), "Starting cash must be positive.");
        }

        return new StrategyConfig(type, startingCash, MaxPositionFractionFor(type));
    }

    private static decimal MaxPositionFractionFor(StrategyType type) => type switch
    {
        StrategyType.Conservative => 0.10m,
        StrategyType.Balanced => 0.20m,
        StrategyType.Aggressive => 0.35m,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown strategy type.")
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Type;
        yield return StartingCash;
        yield return MaxPositionFraction;
    }
}

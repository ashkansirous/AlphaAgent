using AlphaAgent.Domain.Portfolios;
using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Domain.Tests.Portfolios;

public class StrategyConfigTests
{
    [Theory]
    [InlineData(StrategyType.Conservative, 0.10)]
    [InlineData(StrategyType.Balanced, 0.20)]
    [InlineData(StrategyType.Aggressive, 0.35)]
    public void Create_MapsStrategyToDeterministicMaxPositionFraction(StrategyType type, decimal expected)
    {
        var config = StrategyConfig.Create(type, 10_000m);

        Assert.Equal(expected, config.MaxPositionFraction);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Create_NonPositiveStartingCash_Throws(decimal startingCash)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StrategyConfig.Create(StrategyType.Balanced, startingCash));
    }
}

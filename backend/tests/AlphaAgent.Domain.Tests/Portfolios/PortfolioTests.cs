using AlphaAgent.Domain.Portfolios;
using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Domain.Tests.Portfolios;

public class PortfolioTests
{
    private static Portfolio NewPortfolio() =>
        Portfolio.Create(Guid.NewGuid(), "Tech", StrategyConfig.Create(StrategyType.Balanced, 10_000m));

    [Fact]
    public void AddHolding_AddsPositionWithGivenQuantity()
    {
        var portfolio = NewPortfolio();

        portfolio.AddHolding(Ticker.From("msft"), 5m);

        var holding = Assert.Single(portfolio.Holdings);
        Assert.Equal("MSFT", holding.Ticker.Symbol);
        Assert.Equal(5m, holding.Quantity);
    }

    [Fact]
    public void AddHolding_DuplicateTicker_Throws()
    {
        var portfolio = NewPortfolio();
        portfolio.AddHolding(Ticker.From("NVDA"), 1m);

        Assert.Throws<InvalidOperationException>(() => portfolio.AddHolding(Ticker.From("nvda"), 2m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void AddHolding_NonPositiveQuantity_Throws(int quantity)
    {
        var portfolio = NewPortfolio();

        Assert.Throws<ArgumentOutOfRangeException>(() => portfolio.AddHolding(Ticker.From("AAPL"), quantity));
    }

    [Fact]
    public void ChangeHoldingQuantity_UpdatesExistingPosition()
    {
        var portfolio = NewPortfolio();
        portfolio.AddHolding(Ticker.From("MSFT"), 1m);

        portfolio.ChangeHoldingQuantity(Ticker.From("MSFT"), 9m);

        Assert.Equal(9m, Assert.Single(portfolio.Holdings).Quantity);
    }

    [Fact]
    public void RemoveHolding_DeletesPosition()
    {
        var portfolio = NewPortfolio();
        portfolio.AddHolding(Ticker.From("MSFT"), 1m);

        portfolio.RemoveHolding(Ticker.From("MSFT"));

        Assert.Empty(portfolio.Holdings);
    }

    [Fact]
    public void RemoveHolding_MissingTicker_Throws()
    {
        var portfolio = NewPortfolio();

        Assert.Throws<InvalidOperationException>(() => portfolio.RemoveHolding(Ticker.From("TSLA")));
    }
}

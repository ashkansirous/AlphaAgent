using AlphaAgent.Contracts.Portfolios;
using AlphaAgent.Domain.Portfolios;
using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Api.Application.Portfolios;

// Projects the Portfolio aggregate to its API contract, pricing each holding
// through the current price provider. Lives in the application layer so the
// Domain stays free of presentation concerns.
internal sealed class PortfolioMapper
{
    private readonly IPriceProvider _prices;

    public PortfolioMapper(IPriceProvider prices) => _prices = prices;

    public PortfolioResponse ToResponse(Portfolio portfolio)
    {
        var holdings = portfolio.Holdings.Select(ToHolding).ToList();
        var holdingsValue = holdings.Sum(h => h.MarketValue);
        return new PortfolioResponse(
            portfolio.Id,
            portfolio.Name,
            portfolio.Strategy.Type,
            portfolio.Strategy.StartingCash,
            holdingsValue,
            holdings);
    }

    private HoldingResponse ToHolding(Holding holding)
    {
        var price = _prices.GetPrice(holding.Ticker);
        return new HoldingResponse(holding.Ticker.Symbol, holding.Quantity, price, price * holding.Quantity);
    }
}

using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Infrastructure.Prices;

// Deterministic stand-in for a live price feed: known tickers get realistic
// prices; anything else gets a stable price derived from the symbol so the
// treemap renders consistently in dev and tests.
internal sealed class SeededPriceProvider : IPriceProvider
{
    private static readonly IReadOnlyDictionary<string, decimal> SeedPrices = new Dictionary<string, decimal>
    {
        ["MSFT"] = 432.65m,
        ["NVDA"] = 121.40m,
        ["AAPL"] = 213.25m,
        ["GOOGL"] = 178.10m,
        ["AMZN"] = 197.85m,
        ["META"] = 504.30m,
        ["TSLA"] = 248.50m
    };

    public decimal GetPrice(Ticker ticker) =>
        SeedPrices.TryGetValue(ticker.Symbol, out var price) ? price : DerivePrice(ticker.Symbol);

    private static decimal DerivePrice(string symbol)
    {
        var seed = symbol.Aggregate(0, (acc, c) => acc + c);
        return 50m + seed % 450;
    }
}

using AlphaAgent.Domain.Common;
using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Domain.Portfolios;

// A position within a Portfolio aggregate: how many shares of one ticker the
// user holds. Market value is computed at the application layer from a live or
// mock price — Holding deliberately stores no price so it can't drift stale.
public sealed class Holding : Entity
{
    private Holding()
    {
    }

    internal Holding(Guid id, Guid portfolioId, Ticker ticker, decimal quantity)
        : base(id)
    {
        PortfolioId = portfolioId;
        Ticker = ticker;
        Quantity = quantity;
    }

    public Guid PortfolioId { get; private init; }

    public Ticker Ticker { get; private set; } = null!;

    public decimal Quantity { get; private set; }

    internal void ChangeQuantity(decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Holding quantity must be positive.");
        }

        Quantity = quantity;
    }
}

using AlphaAgent.Domain.Common;
using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Domain.Portfolios;

// Aggregate root owning a user's holdings and chosen strategy. All holding
// mutations go through these methods so invariants (positive quantity, one
// entry per ticker) hold regardless of the caller.
public sealed class Portfolio : Entity, IAggregateRoot
{
    private readonly List<Holding> _holdings = new();

    private Portfolio()
    {
    }

    private Portfolio(Guid id, Guid userId, string name, StrategyConfig strategy)
        : base(id)
    {
        UserId = userId;
        Name = name;
        Strategy = strategy;
        CreatedOnUtc = DateTime.UtcNow;
    }

    public Guid UserId { get; private init; }

    public string Name { get; private set; } = string.Empty;

    public StrategyConfig Strategy { get; private set; } = null!;

    public DateTime CreatedOnUtc { get; private init; }

    public IReadOnlyCollection<Holding> Holdings => _holdings.AsReadOnly();

    public static Portfolio Create(Guid userId, string name, StrategyConfig strategy)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Portfolio name is required.", nameof(name));
        }

        return new Portfolio(Guid.NewGuid(), userId, name.Trim(), strategy);
    }

    public Holding AddHolding(Ticker ticker, decimal quantity)
    {
        if (Find(ticker) is not null)
        {
            throw new InvalidOperationException($"Ticker {ticker} is already held in this portfolio.");
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Holding quantity must be positive.");
        }

        var holding = new Holding(Guid.NewGuid(), Id, ticker, quantity);
        _holdings.Add(holding);
        return holding;
    }

    public void ChangeHoldingQuantity(Ticker ticker, decimal quantity) =>
        Required(ticker).ChangeQuantity(quantity);

    public void RemoveHolding(Ticker ticker) => _holdings.Remove(Required(ticker));

    private Holding Required(Ticker ticker) =>
        Find(ticker) ?? throw new InvalidOperationException($"Ticker {ticker} is not held in this portfolio.");

    private Holding? Find(Ticker ticker) => _holdings.SingleOrDefault(h => h.Ticker == ticker);
}

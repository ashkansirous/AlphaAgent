namespace AlphaAgent.Domain.Trading;

// Supplies the current price for a ticker. Slice 1 uses a seeded mock; later
// slices swap in a live feed without touching callers.
public interface IPriceProvider
{
    decimal GetPrice(Ticker ticker);
}

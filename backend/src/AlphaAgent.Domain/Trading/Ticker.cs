using AlphaAgent.Domain.Common;

namespace AlphaAgent.Domain.Trading;

// A normalized equity symbol (e.g. MSFT, NVDA). Always upper-cased so the same
// company never appears under two casings across portfolios and the watchlist.
public sealed class Ticker : ValueObject
{
    public const int MaxLength = 6;

    private Ticker(string symbol) => Symbol = symbol;

    public string Symbol { get; }

    public static Ticker From(string? raw)
    {
        var symbol = Normalize(raw);
        if (!IsValid(symbol))
        {
            throw new ArgumentException($"'{raw}' is not a valid ticker symbol.", nameof(raw));
        }

        return new Ticker(symbol);
    }

    private static string Normalize(string? raw) => raw?.Trim().ToUpperInvariant() ?? string.Empty;

    private static bool IsValid(string symbol) =>
        symbol.Length is > 0 and <= MaxLength &&
        symbol.All(c => char.IsAsciiLetterUpper(c) || c == '.');

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Symbol;
    }

    public override string ToString() => Symbol;
}

using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Domain.Tests.Trading;

public class TickerTests
{
    [Theory]
    [InlineData("msft", "MSFT")]
    [InlineData("  nvda ", "NVDA")]
    [InlineData("BRK.B", "BRK.B")]
    public void From_NormalizesToUpperCase(string raw, string expected)
    {
        Assert.Equal(expected, Ticker.From(raw).Symbol);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("TOOLONGSYM")]
    [InlineData("AB1")]
    public void From_InvalidSymbol_Throws(string? raw)
    {
        Assert.Throws<ArgumentException>(() => Ticker.From(raw));
    }

    [Fact]
    public void Equality_IsCaseInsensitiveAfterNormalization()
    {
        Assert.Equal(Ticker.From("aapl"), Ticker.From("AAPL"));
    }
}

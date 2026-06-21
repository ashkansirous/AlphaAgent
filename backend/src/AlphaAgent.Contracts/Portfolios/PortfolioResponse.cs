using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Contracts.Portfolios;

public sealed record PortfolioResponse(
    Guid Id,
    string Name,
    StrategyType Strategy,
    decimal StartingCash,
    decimal HoldingsValue,
    IReadOnlyList<HoldingResponse> Holdings);

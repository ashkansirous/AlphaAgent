namespace AlphaAgent.Contracts.Portfolios;

// A position with its current mock price and derived market value. The treemap
// sizes each tile by MarketValue.
public sealed record HoldingResponse(string Ticker, decimal Quantity, decimal Price, decimal MarketValue);

namespace AlphaAgent.Api.Constants;

public static class RouteKeys
{
    public const string Health = "/health";

    public const string AuthLogin = "/api/auth/login";
    public const string AuthLogout = "/api/auth/logout";
    public const string AuthMe = "/api/auth/me";

    public const string Portfolios = "/api/portfolios";
    public const string PortfolioById = "/api/portfolios/{portfolioId:guid}";
    public const string PortfolioHoldings = "/api/portfolios/{portfolioId:guid}/holdings";
    public const string PortfolioHoldingByTicker = "/api/portfolios/{portfolioId:guid}/holdings/{ticker}";
}

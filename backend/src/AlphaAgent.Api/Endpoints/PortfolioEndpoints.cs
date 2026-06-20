using System.Security.Claims;
using AlphaAgent.Api.Application.Portfolios;
using AlphaAgent.Api.Auth;
using AlphaAgent.Api.Constants;
using AlphaAgent.Contracts.Portfolios;

namespace AlphaAgent.Api.Endpoints;

public static class PortfolioEndpoints
{
    public static IEndpointRouteBuilder MapPortfolioEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost(RouteKeys.Portfolios, Create).RequireAuthorization();
        app.MapGet(RouteKeys.Portfolios, List).RequireAuthorization();
        app.MapGet(RouteKeys.PortfolioById, Get).RequireAuthorization();
        app.MapPost(RouteKeys.PortfolioHoldings, AddHolding).RequireAuthorization();
        app.MapPut(RouteKeys.PortfolioHoldingByTicker, UpdateHolding).RequireAuthorization();
        app.MapDelete(RouteKeys.PortfolioHoldingByTicker, RemoveHolding).RequireAuthorization();
        return app;
    }

    private static async Task<IResult> Create(ClaimsPrincipal user, IPortfolioService service, CreatePortfolioRequest request, CancellationToken cancellationToken)
    {
        var response = await service.CreateAsync(user.GetLocalUserId(), request, cancellationToken);
        return Results.Created($"{RouteKeys.Portfolios}/{response.Id}", response);
    }

    private static async Task<IResult> List(ClaimsPrincipal user, IPortfolioService service, CancellationToken cancellationToken)
    {
        var response = await service.ListAsync(user.GetLocalUserId(), cancellationToken);
        return Results.Ok(response);
    }

    private static async Task<IResult> Get(ClaimsPrincipal user, IPortfolioService service, Guid portfolioId, CancellationToken cancellationToken)
    {
        var response = await service.GetAsync(user.GetLocalUserId(), portfolioId, cancellationToken);
        return Results.Ok(response);
    }

    private static async Task<IResult> AddHolding(ClaimsPrincipal user, IPortfolioService service, Guid portfolioId, AddHoldingRequest request, CancellationToken cancellationToken)
    {
        var response = await service.AddHoldingAsync(user.GetLocalUserId(), portfolioId, request, cancellationToken);
        return Results.Ok(response);
    }

    private static async Task<IResult> UpdateHolding(ClaimsPrincipal user, IPortfolioService service, Guid portfolioId, string ticker, UpdateHoldingRequest request, CancellationToken cancellationToken)
    {
        var response = await service.UpdateHoldingAsync(user.GetLocalUserId(), portfolioId, ticker, request, cancellationToken);
        return Results.Ok(response);
    }

    private static async Task<IResult> RemoveHolding(ClaimsPrincipal user, IPortfolioService service, Guid portfolioId, string ticker, CancellationToken cancellationToken)
    {
        var response = await service.RemoveHoldingAsync(user.GetLocalUserId(), portfolioId, ticker, cancellationToken);
        return Results.Ok(response);
    }
}

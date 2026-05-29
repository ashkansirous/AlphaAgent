using AlphaAgent.Api.Constants;
using AlphaAgent.Contracts.Health;
using AlphaAgent.Domain.Health;

namespace AlphaAgent.Api.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(RouteKeys.Health, GetHealth);
        return app;
    }

    private static HealthResponse GetHealth() => new(HealthStatus.Ok);
}

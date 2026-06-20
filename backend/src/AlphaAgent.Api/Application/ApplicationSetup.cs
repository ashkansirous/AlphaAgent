using AlphaAgent.Api.Application.Portfolios;

namespace AlphaAgent.Api.Application;

public static class ApplicationSetup
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<PortfolioMapper>();
        services.AddScoped<IPortfolioService, PortfolioService>();
        return services;
    }
}

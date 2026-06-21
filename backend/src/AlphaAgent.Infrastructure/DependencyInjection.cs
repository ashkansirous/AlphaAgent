using AlphaAgent.Domain.Common;
using AlphaAgent.Domain.Portfolios;
using AlphaAgent.Domain.Trading;
using AlphaAgent.Domain.Users;
using AlphaAgent.Infrastructure.Persistence;
using AlphaAgent.Infrastructure.Persistence.Repositories;
using AlphaAgent.Infrastructure.Prices;
using Microsoft.Extensions.DependencyInjection;

namespace AlphaAgent.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddNpgsql<AppDbContext>(connectionString);
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPortfolioRepository, PortfolioRepository>();
        services.AddSingleton<IPriceProvider, SeededPriceProvider>();
        return services;
    }
}

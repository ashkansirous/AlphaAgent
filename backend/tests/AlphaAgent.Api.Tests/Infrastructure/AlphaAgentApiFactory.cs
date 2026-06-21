using AlphaAgent.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AlphaAgent.Api.Tests.Infrastructure;

// Boots the real app but swaps Postgres for a relational SQLite in-memory database
// (which, unlike the EF in-memory provider, supports complex types, value
// converters and indexes) and replaces Google OIDC with a header-driven test
// scheme — so integration tests need no real database or identity provider.
public sealed class AlphaAgentApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public AlphaAgentApiFactory() => _connection.Open();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environments.Production);
        builder.ConfigureTestServices(services =>
        {
            ReplaceDatabaseWithSqlite(services);
            ReplaceAuthenticationWithTestScheme(services);
            CreateSchema(services);
        });
    }

    private void ReplaceDatabaseWithSqlite(IServiceCollection services)
    {
        // AddNpgsql registers the provider both as DbContextOptions and (EF Core 9+)
        // as an additive IDbContextOptionsConfiguration; all of it must go or both
        // providers end up applied to the same context.
        var efDescriptors = services
            .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                || d.ServiceType == typeof(DbContextOptions)
                || d.ServiceType == typeof(AppDbContext)
                || (d.ServiceType.FullName?.Contains("DbContextOptionsConfiguration") ?? false))
            .ToList();

        foreach (var descriptor in efDescriptors)
        {
            services.Remove(descriptor);
        }

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
    }

    private static void ReplaceAuthenticationWithTestScheme(IServiceCollection services)
    {
        services.AddAuthentication(options =>
            {
                options.DefaultScheme = TestAuthHandler.SchemeName;
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
    }

    private static void CreateSchema(IServiceCollection services)
    {
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}

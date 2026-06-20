using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlphaAgent.Infrastructure.Persistence;

public static class MigrationExtensions
{
    // Applies pending EF migrations for local/dev convenience. Skips non-relational
    // providers (e.g. the in-memory provider used by integration tests). Keeping
    // this in Infrastructure means the Api never references EF Core directly.
    public static async Task ApplyMigrationsAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (context.Database.IsRelational())
        {
            await context.Database.MigrateAsync();
        }
    }
}

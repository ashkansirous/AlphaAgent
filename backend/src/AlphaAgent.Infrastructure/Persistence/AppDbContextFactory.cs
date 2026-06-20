using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AlphaAgent.Infrastructure.Persistence;

// Lets `dotnet ef migrations add` build the context without booting the API.
internal sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(PersistenceConstants.DesignTimeConnectionString)
            .Options;

        return new AppDbContext(options);
    }
}

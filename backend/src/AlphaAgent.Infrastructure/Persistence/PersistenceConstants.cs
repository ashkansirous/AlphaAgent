namespace AlphaAgent.Infrastructure.Persistence;

public static class PersistenceConstants
{
    // Key under "ConnectionStrings" in configuration (appsettings / env).
    public const string ConnectionStringName = "Postgres";

    // Connection string used by `dotnet ef` at design time; matches docker-compose.
    public const string DesignTimeConnectionString =
        "Host=localhost;Port=5432;Database=alphaagent;Username=alphaagent;Password=alphaagent";
}

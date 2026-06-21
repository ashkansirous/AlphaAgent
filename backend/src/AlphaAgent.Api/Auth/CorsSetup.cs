using AlphaAgent.Api.Constants;

namespace AlphaAgent.Api.Auth;

public static class CorsSetup
{
    // The SPA calls the API cross-origin and relies on the session cookie, so the
    // policy must name the exact origin and allow credentials (wildcards are illegal there).
    public static IServiceCollection AddSpaCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origin = configuration[CorsConstants.AllowedOriginKey] ?? CorsConstants.DefaultSpaOrigin;

        services.AddCors(options => options.AddPolicy(CorsConstants.SpaPolicy, policy =>
            policy.WithOrigins(origin)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()));

        return services;
    }
}

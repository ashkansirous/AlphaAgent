namespace AlphaAgent.Api.Constants;

public static class CorsConstants
{
    public const string SpaPolicy = "spa";

    // Configuration key holding the allowed SPA origin (Vite dev server by default).
    public const string AllowedOriginKey = "Cors:SpaOrigin";

    public const string DefaultSpaOrigin = "http://localhost:5173";
}

using System.Security.Claims;
using AlphaAgent.Api.Constants;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace AlphaAgent.Api.Auth;

public static class AuthenticationSetup
{
    private const string GoogleAuthority = "https://accounts.google.com";

    public static IServiceCollection AddAppAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IUserProvisioningService, UserProvisioningService>();

        // Google OIDC needs real credentials; without them (local dev / tests) we
        // register cookie auth only so the app still boots. Login is unavailable
        // until ClientId/ClientSecret are configured.
        var googleConfigured = !string.IsNullOrWhiteSpace(configuration.GetSection(AuthConstants.GoogleSection)["ClientId"]);

        var authentication = services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = googleConfigured
                    ? OpenIdConnectDefaults.AuthenticationScheme
                    : CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(ConfigureCookie);

        if (googleConfigured)
        {
            authentication.AddOpenIdConnect(options => ConfigureGoogle(options, configuration));
        }

        services.AddAuthorization();
        return services;
    }

    private static void ConfigureCookie(CookieAuthenticationOptions options)
    {
        options.Cookie.Name = AuthConstants.SessionCookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Events.OnRedirectToLogin = RewriteApiChallengeToStatusCode(StatusCodes.Status401Unauthorized);
        options.Events.OnRedirectToAccessDenied = RewriteApiChallengeToStatusCode(StatusCodes.Status403Forbidden);
    }

    private static void ConfigureGoogle(OpenIdConnectOptions options, IConfiguration configuration)
    {
        var google = configuration.GetSection(AuthConstants.GoogleSection);
        options.Authority = GoogleAuthority;
        options.ClientId = google["ClientId"];
        options.ClientSecret = google["ClientSecret"];
        options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.ResponseType = OpenIdConnectResponseType.Code;
        options.SaveTokens = true;
        options.MapInboundClaims = false;
        options.TokenValidationParameters.NameClaimType = JwtRegisteredClaimNames.Name;

        options.Scope.Clear();
        options.Scope.Add(OpenIdConnectScope.OpenId);
        options.Scope.Add(OpenIdConnectScope.Email);
        options.Scope.Add("profile");

        options.Events.OnTokenValidated = ProvisionLocalUserAsync;
    }

    private static async Task ProvisionLocalUserAsync(TokenValidatedContext context)
    {
        var identity = (ClaimsIdentity)context.Principal!.Identity!;
        var subject = identity.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
        var email = identity.FindFirst(JwtRegisteredClaimNames.Email)?.Value ?? string.Empty;
        var displayName = identity.FindFirst(JwtRegisteredClaimNames.Name)?.Value ?? string.Empty;

        var provisioning = context.HttpContext.RequestServices.GetRequiredService<IUserProvisioningService>();
        var user = await provisioning.EnsureUserAsync(subject, email, displayName, context.HttpContext.RequestAborted);

        identity.AddClaim(new Claim(AuthConstants.LocalUserIdClaim, user.Id.ToString()));
    }

    private static Func<Microsoft.AspNetCore.Authentication.RedirectContext<CookieAuthenticationOptions>, Task> RewriteApiChallengeToStatusCode(int statusCode) =>
        context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = statusCode;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
}

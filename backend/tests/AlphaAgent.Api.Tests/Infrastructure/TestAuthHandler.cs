using System.Security.Claims;
using System.Text.Encodings.Web;
using AlphaAgent.Api.Auth;
using AlphaAgent.Api.Constants;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AlphaAgent.Api.Tests.Infrastructure;

// Authenticates a request only when it carries the test subject header, so the
// same handler exercises both the 401 path and the authenticated path. It runs
// the real provisioning service so a backing user row exists (satisfying the
// portfolio -> user foreign key, exactly as Google sign-in would in production).
internal sealed class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "Test";
    public const string SubjectHeader = "X-Test-Subject";

    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(SubjectHeader, out var subjectValues))
        {
            return AuthenticateResult.NoResult();
        }

        var subject = subjectValues.ToString();
        var email = $"{subject}@example.com";
        var provisioning = Context.RequestServices.GetRequiredService<IUserProvisioningService>();
        var user = await provisioning.EnsureUserAsync(subject, email, "Test User", Context.RequestAborted);

        var claims = new[]
        {
            new Claim(AuthConstants.LocalUserIdClaim, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(JwtRegisteredClaimNames.Name, user.DisplayName)
        };

        var ticket = new AuthenticationTicket(
            new ClaimsPrincipal(new ClaimsIdentity(claims, SchemeName)),
            SchemeName);
        return AuthenticateResult.Success(ticket);
    }
}

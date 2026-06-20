using System.Security.Claims;
using AlphaAgent.Api.Constants;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AlphaAgent.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetLocalUserId(this ClaimsPrincipal principal)
    {
        var raw = principal.FindFirstValue(AuthConstants.LocalUserIdClaim);
        return Guid.TryParse(raw, out var id)
            ? id
            : throw new InvalidOperationException("Authenticated principal is missing a local user id claim.");
    }

    public static string GetEmail(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(JwtRegisteredClaimNames.Email) ?? string.Empty;

    public static string GetDisplayName(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(JwtRegisteredClaimNames.Name) ?? string.Empty;
}

using AlphaAgent.Api.Auth;
using AlphaAgent.Api.Constants;
using AlphaAgent.Contracts.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;

namespace AlphaAgent.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet(RouteKeys.AuthLogin, StartLogin);
        app.MapPost(RouteKeys.AuthLogout, Logout);
        app.MapGet(RouteKeys.AuthMe, GetCurrentUser).RequireAuthorization();
        return app;
    }

    private static IResult StartLogin([FromQuery] string? returnUrl)
    {
        var properties = new AuthenticationProperties { RedirectUri = returnUrl ?? AuthConstants.PostLoginReturnPath };
        return Results.Challenge(properties, [OpenIdConnectDefaults.AuthenticationScheme]);
    }

    private static IResult Logout()
    {
        var properties = new AuthenticationProperties { RedirectUri = AuthConstants.PostLogoutReturnPath };
        return Results.SignOut(properties, [CookieAuthenticationDefaults.AuthenticationScheme]);
    }

    private static IResult GetCurrentUser(HttpContext context)
    {
        var user = context.User;
        var response = new CurrentUserResponse(user.GetLocalUserId(), user.GetEmail(), user.GetDisplayName());
        return Results.Ok(response);
    }
}

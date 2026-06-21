namespace AlphaAgent.Api.Constants;

public static class AuthConstants
{
    // Configuration section holding the Google OIDC client settings.
    public const string GoogleSection = "Authentication:Google";

    // Custom claim carrying our local User.Id (distinct from Google's subject).
    public const string LocalUserIdClaim = "aa_uid";

    // Name of the session cookie issued to the SPA after sign-in.
    public const string SessionCookieName = "aa_session";

    // Where to send the browser after a successful login / logout.
    public const string PostLoginReturnPath = "/";
    public const string PostLogoutReturnPath = "/";
}

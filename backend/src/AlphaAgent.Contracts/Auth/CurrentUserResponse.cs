namespace AlphaAgent.Contracts.Auth;

// The signed-in user as the SPA needs it. Returned by GET /api/auth/me.
public sealed record CurrentUserResponse(Guid Id, string Email, string DisplayName);

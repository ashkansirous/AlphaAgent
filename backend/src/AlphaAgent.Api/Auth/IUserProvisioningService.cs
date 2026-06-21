using AlphaAgent.Domain.Users;

namespace AlphaAgent.Api.Auth;

// Maps an external Google identity onto a local User, creating one on first sign-in.
public interface IUserProvisioningService
{
    Task<User> EnsureUserAsync(
        string googleSubjectId,
        string email,
        string displayName,
        CancellationToken cancellationToken = default);
}

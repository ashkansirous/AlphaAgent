using AlphaAgent.Domain.Common;
using AlphaAgent.Domain.Users;

namespace AlphaAgent.Api.Auth;

internal sealed class UserProvisioningService : IUserProvisioningService
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;

    public UserProvisioningService(IUserRepository users, IUnitOfWork unitOfWork)
    {
        _users = users;
        _unitOfWork = unitOfWork;
    }

    public async Task<User> EnsureUserAsync(
        string googleSubjectId,
        string email,
        string displayName,
        CancellationToken cancellationToken = default)
    {
        var existing = await _users.GetByGoogleSubjectAsync(googleSubjectId, cancellationToken);
        if (existing is not null)
        {
            return await SyncProfileAsync(existing, email, displayName, cancellationToken);
        }

        var user = User.Register(googleSubjectId, email, displayName);
        _users.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return user;
    }

    private async Task<User> SyncProfileAsync(User user, string email, string displayName, CancellationToken cancellationToken)
    {
        if (user.Email == email && user.DisplayName == displayName)
        {
            return user;
        }

        user.UpdateProfile(email, displayName);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return user;
    }
}

using AlphaAgent.Domain.Common;

namespace AlphaAgent.Domain.Users;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByGoogleSubjectAsync(string googleSubjectId, CancellationToken cancellationToken = default);
}

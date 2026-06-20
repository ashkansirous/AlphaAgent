using AlphaAgent.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace AlphaAgent.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context) => _context = context;

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByGoogleSubjectAsync(string googleSubjectId, CancellationToken cancellationToken = default) =>
        _context.Users.FirstOrDefaultAsync(u => u.GoogleSubjectId == googleSubjectId, cancellationToken);

    public void Add(User aggregate) => _context.Users.Add(aggregate);

    public void Remove(User aggregate) => _context.Users.Remove(aggregate);
}

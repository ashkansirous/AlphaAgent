namespace AlphaAgent.Domain.Common;

// Commits all changes tracked across repositories in one transaction.
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

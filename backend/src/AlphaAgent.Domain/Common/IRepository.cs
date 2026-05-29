namespace AlphaAgent.Domain.Common;

public interface IRepository<T> where T : Entity, IAggregateRoot
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    void Add(T aggregate);

    void Remove(T aggregate);
}

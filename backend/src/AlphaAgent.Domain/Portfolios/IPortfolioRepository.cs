using AlphaAgent.Domain.Common;

namespace AlphaAgent.Domain.Portfolios;

public interface IPortfolioRepository : IRepository<Portfolio>
{
    Task<IReadOnlyList<Portfolio>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default);
}

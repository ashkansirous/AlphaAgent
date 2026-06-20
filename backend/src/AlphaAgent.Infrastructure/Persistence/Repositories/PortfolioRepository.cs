using AlphaAgent.Domain.Portfolios;
using Microsoft.EntityFrameworkCore;

namespace AlphaAgent.Infrastructure.Persistence.Repositories;

internal sealed class PortfolioRepository : IPortfolioRepository
{
    private readonly AppDbContext _context;

    public PortfolioRepository(AppDbContext context) => _context = context;

    public Task<Portfolio?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Portfolios.Include(p => p.Holdings).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Portfolio>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _context.Portfolios
            .Include(p => p.Holdings)
            .Where(p => p.UserId == userId)
            .ToListAsync(cancellationToken);

    public void Add(Portfolio aggregate) => _context.Portfolios.Add(aggregate);

    public void Remove(Portfolio aggregate) => _context.Portfolios.Remove(aggregate);
}

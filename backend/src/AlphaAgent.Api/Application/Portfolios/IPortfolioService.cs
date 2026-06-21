using AlphaAgent.Contracts.Portfolios;

namespace AlphaAgent.Api.Application.Portfolios;

public interface IPortfolioService
{
    Task<PortfolioResponse> CreateAsync(Guid userId, CreatePortfolioRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PortfolioResponse>> ListAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<PortfolioResponse> GetAsync(Guid userId, Guid portfolioId, CancellationToken cancellationToken = default);

    Task<PortfolioResponse> AddHoldingAsync(Guid userId, Guid portfolioId, AddHoldingRequest request, CancellationToken cancellationToken = default);

    Task<PortfolioResponse> UpdateHoldingAsync(Guid userId, Guid portfolioId, string ticker, UpdateHoldingRequest request, CancellationToken cancellationToken = default);

    Task<PortfolioResponse> RemoveHoldingAsync(Guid userId, Guid portfolioId, string ticker, CancellationToken cancellationToken = default);
}

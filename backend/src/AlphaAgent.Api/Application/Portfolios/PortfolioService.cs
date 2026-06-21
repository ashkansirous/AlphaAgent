using AlphaAgent.Api.Common;
using AlphaAgent.Contracts.Portfolios;
using AlphaAgent.Domain.Common;
using AlphaAgent.Domain.Portfolios;
using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Api.Application.Portfolios;

internal sealed class PortfolioService : IPortfolioService
{
    private readonly IPortfolioRepository _portfolios;
    private readonly IUnitOfWork _unitOfWork;
    private readonly PortfolioMapper _mapper;

    public PortfolioService(IPortfolioRepository portfolios, IUnitOfWork unitOfWork, PortfolioMapper mapper)
    {
        _portfolios = portfolios;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PortfolioResponse> CreateAsync(Guid userId, CreatePortfolioRequest request, CancellationToken cancellationToken = default)
    {
        var name = Required(request.Name, nameof(request.Name));
        var strategy = Required(request.Strategy, nameof(request.Strategy));
        var startingCash = Required(request.StartingCash, nameof(request.StartingCash));

        var portfolio = Portfolio.Create(userId, name, StrategyConfig.Create(strategy, startingCash));
        _portfolios.Add(portfolio);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.ToResponse(portfolio);
    }

    public async Task<IReadOnlyList<PortfolioResponse>> ListAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var portfolios = await _portfolios.ListByUserAsync(userId, cancellationToken);
        return portfolios.Select(_mapper.ToResponse).ToList();
    }

    public async Task<PortfolioResponse> GetAsync(Guid userId, Guid portfolioId, CancellationToken cancellationToken = default)
    {
        var portfolio = await LoadOwnedAsync(userId, portfolioId, cancellationToken);
        return _mapper.ToResponse(portfolio);
    }

    public async Task<PortfolioResponse> AddHoldingAsync(Guid userId, Guid portfolioId, AddHoldingRequest request, CancellationToken cancellationToken = default)
    {
        var portfolio = await LoadOwnedAsync(userId, portfolioId, cancellationToken);
        var quantity = Required(request.Quantity, nameof(request.Quantity));
        portfolio.AddHolding(Ticker.From(request.Ticker), quantity);
        return await SaveAndMapAsync(portfolio, cancellationToken);
    }

    public async Task<PortfolioResponse> UpdateHoldingAsync(Guid userId, Guid portfolioId, string ticker, UpdateHoldingRequest request, CancellationToken cancellationToken = default)
    {
        var portfolio = await LoadOwnedAsync(userId, portfolioId, cancellationToken);
        var quantity = Required(request.Quantity, nameof(request.Quantity));
        portfolio.ChangeHoldingQuantity(Ticker.From(ticker), quantity);
        return await SaveAndMapAsync(portfolio, cancellationToken);
    }

    public async Task<PortfolioResponse> RemoveHoldingAsync(Guid userId, Guid portfolioId, string ticker, CancellationToken cancellationToken = default)
    {
        var portfolio = await LoadOwnedAsync(userId, portfolioId, cancellationToken);
        portfolio.RemoveHolding(Ticker.From(ticker));
        return await SaveAndMapAsync(portfolio, cancellationToken);
    }

    private async Task<PortfolioResponse> SaveAndMapAsync(Portfolio portfolio, CancellationToken cancellationToken)
    {
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.ToResponse(portfolio);
    }

    private async Task<Portfolio> LoadOwnedAsync(Guid userId, Guid portfolioId, CancellationToken cancellationToken)
    {
        var portfolio = await _portfolios.GetByIdAsync(portfolioId, cancellationToken);
        if (portfolio is null || portfolio.UserId != userId)
        {
            throw new NotFoundException($"Portfolio {portfolioId} was not found.");
        }

        return portfolio;
    }

    private static string Required(string? value, string name) =>
        string.IsNullOrWhiteSpace(value) ? throw new ArgumentException($"{name} is required.", name) : value;

    private static T Required<T>(T? value, string name) where T : struct =>
        value ?? throw new ArgumentException($"{name} is required.", name);
}

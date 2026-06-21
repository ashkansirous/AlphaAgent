using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AlphaAgent.Api.Constants;
using AlphaAgent.Api.Tests.Infrastructure;
using AlphaAgent.Contracts.Auth;
using AlphaAgent.Contracts.Portfolios;
using AlphaAgent.Domain.Trading;

namespace AlphaAgent.Api.Tests;

public class PortfolioApiTests : IClassFixture<AlphaAgentApiFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly AlphaAgentApiFactory _factory;

    public PortfolioApiTests(AlphaAgentApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Me_withoutAuthentication_returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync(RouteKeys.AuthMe);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_whenAuthenticated_returnsCurrentUser()
    {
        var client = CreateAuthenticatedClient("user-me");

        var user = await client.GetFromJsonAsync<CurrentUserResponse>(RouteKeys.AuthMe, JsonOptions);

        Assert.NotNull(user);
        Assert.NotEqual(Guid.Empty, user!.Id);
        Assert.Equal("user-me@example.com", user.Email);
    }

    [Fact]
    public async Task CreatePortfolio_persistsStrategyAndStartingCash()
    {
        var client = CreateAuthenticatedClient("user-create");

        var portfolio = await CreatePortfolioAsync(client);

        Assert.Equal("Tech", portfolio.Name);
        Assert.Equal(StrategyType.Balanced, portfolio.Strategy);
        Assert.Equal(10_000m, portfolio.StartingCash);
        Assert.Empty(portfolio.Holdings);
    }

    [Fact]
    public async Task AddHolding_computesMarketValueFromMockPrice()
    {
        var client = CreateAuthenticatedClient("user-add");
        var portfolio = await CreatePortfolioAsync(client);

        var response = await client.PostAsJsonAsync(
            HoldingsPath(portfolio.Id),
            new { ticker = "MSFT", quantity = 2m },
            JsonOptions);

        response.EnsureSuccessStatusCode();
        var updated = await response.Content.ReadFromJsonAsync<PortfolioResponse>(JsonOptions);
        var holding = Assert.Single(updated!.Holdings);
        Assert.Equal("MSFT", holding.Ticker);
        Assert.Equal(holding.Price * 2m, holding.MarketValue);
        Assert.Equal(holding.MarketValue, updated.HoldingsValue);
    }

    [Fact]
    public async Task RemoveHolding_leavesPortfolioEmpty()
    {
        var client = CreateAuthenticatedClient("user-remove");
        var portfolio = await CreatePortfolioAsync(client);
        await client.PostAsJsonAsync(HoldingsPath(portfolio.Id), new { ticker = "NVDA", quantity = 3m }, JsonOptions);

        var response = await client.DeleteAsync($"{HoldingsPath(portfolio.Id)}/NVDA");

        response.EnsureSuccessStatusCode();
        var updated = await response.Content.ReadFromJsonAsync<PortfolioResponse>(JsonOptions);
        Assert.Empty(updated!.Holdings);
    }

    [Fact]
    public async Task GetPortfolio_ownedByAnotherUser_returns404()
    {
        var owner = CreateAuthenticatedClient("user-owner");
        var portfolio = await CreatePortfolioAsync(owner);
        var intruder = CreateAuthenticatedClient("user-intruder");

        var response = await intruder.GetAsync($"{RouteKeys.Portfolios}/{portfolio.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<PortfolioResponse> CreatePortfolioAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            RouteKeys.Portfolios,
            new { name = "Tech", strategy = "Balanced", startingCash = 10_000m },
            JsonOptions);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PortfolioResponse>(JsonOptions))!;
    }

    private static string HoldingsPath(Guid portfolioId) => $"{RouteKeys.Portfolios}/{portfolioId}/holdings";

    private HttpClient CreateAuthenticatedClient(string subject)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.SubjectHeader, subject);
        return client;
    }
}

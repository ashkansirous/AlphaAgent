using System.Net;
using AlphaAgent.Api.Constants;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace AlphaAgent.Api.Tests;

public class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_returns_200_ok()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync(RouteKeys.Health);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}

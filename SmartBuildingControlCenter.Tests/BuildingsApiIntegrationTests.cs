using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SmartBuildingControlCenter.Tests;

public class BuildingsApiIntegrationTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public BuildingsApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetBuildingStatistics_ShouldReturnOk()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/buildings/statistics");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}

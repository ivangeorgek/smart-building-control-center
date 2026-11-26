using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using SmartBuildingControlCenter.Api.Models;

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

    [Fact]
    public async Task GetBuildingStatistics_ShouldReturnCorrectStatistics()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/buildings/statistics");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var statistics = await response.Content.ReadFromJsonAsync<BuildingStatistics>();
        Assert.NotNull(statistics);
        Assert.Equal(12, statistics.TotalRooms);
        Assert.Equal(1, statistics.OccupiedRooms);
        Assert.Equal(11, statistics.UnoccupiedRooms);
        Assert.Equal(statistics.TotalRooms,
            statistics.OccupiedRooms + statistics.UnoccupiedRooms);
        Assert.InRange(statistics.OccupancyPercentage, 8.33, 8.34);
    }
}

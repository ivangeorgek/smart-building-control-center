using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using SmartBuildingControlCenter.Api.Models;

namespace SmartBuildingControlCenter.Tests;

public class FloorsApiIntegrationTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public FloorsApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetFloorStatistics_ShouldReturnCorrectStatistics()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/floors/1/statistics");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var statistics = await response.Content.ReadFromJsonAsync<FloorStatistics>();
        Assert.NotNull(statistics);
        Assert.Equal(1, statistics.FloorNumber);
        Assert.Equal(4, statistics.TotalRooms);
        Assert.Equal(1, statistics.OccupiedRooms);
        Assert.Equal(3, statistics.UnoccupiedRooms);
        Assert.Equal(statistics.TotalRooms,
            statistics.OccupiedRooms + statistics.UnoccupiedRooms);
        Assert.Equal(25, statistics.OccupancyPercentage);
    }

    [Fact]
    public async Task GetFloorStatistics_ShouldReturnNotFound_WhenFloorNumberDoesNotExist()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/floors/999/statistics");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 0)]
    [InlineData(3, 0)]
    public async Task GetOccupiedRoomCountByFloor_ShouldReturnCorrectCount(
        int floorNumber, int expectedCount)
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync($"/api/floors/{floorNumber}/occupied-count");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var count = await response.Content.ReadFromJsonAsync<int>();
        Assert.Equal(expectedCount, count);
    }

    [Fact]
    public async Task GetOccupiedRoomCountByFloor_ShouldReturnNotFound_WhenFloorDoesNotExist()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/floors/999/occupied-count");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

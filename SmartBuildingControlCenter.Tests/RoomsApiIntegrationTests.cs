using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using SmartBuildingControlCenter.Api.Models;

namespace SmartBuildingControlCenter.Tests;

public class RoomsApiIntegrationTests
{
    [Fact]
    public async Task GetOccupiedRoomCount_ShouldReturnOneInitially()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/rooms/occupied-count");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<int>();
        Assert.Equal(1, result);
    }

    [Fact]
    public async Task GetRoomByNumber_ShouldReturnNotFound_WhenRoomDoesNotExist()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/rooms/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SetRoomOccupancy_ShouldUpdateOccupiedRoomCount()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var putResponse = await client.PutAsJsonAsync("/api/rooms/101/occupancy", true);

        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);

        var getResponse = await client.GetAsync("/api/rooms/occupied-count");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var result = await getResponse.Content.ReadFromJsonAsync<int>();
        Assert.Equal(2, result);
    }

    [Fact]
    public async Task SetRoomOccupancy_ShouldNotChangeState_WhenRoomDoesNotExist()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var beforeResponse = await client.GetAsync("/api/rooms/occupied-count");
        Assert.Equal(HttpStatusCode.OK, beforeResponse.StatusCode);
        var countBefore = await beforeResponse.Content.ReadFromJsonAsync<int>();

        // 404 for Non-existing room's occupancy update
        var putResponse = await client.PutAsJsonAsync("/api/rooms/999/occupancy", true);
        Assert.Equal(HttpStatusCode.NotFound, putResponse.StatusCode);

        // Room occupancy count shouldn't change
        var afterResponse = await client.GetAsync("/api/rooms/occupied-count");
        Assert.Equal(HttpStatusCode.OK, afterResponse.StatusCode);
        var countAfter = await afterResponse.Content.ReadFromJsonAsync<int>();
        Assert.Equal(countBefore, countAfter);
    }

    [Fact]
    public async Task SetRoomTemperature_ShouldUpdateRoomTemperature()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        var updateTempResponse = await client.PutAsJsonAsync("/api/rooms/101/temperature", 22.5);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, updateTempResponse.StatusCode);

        // Act
        var getRoomResponse = await client.GetAsync("/api/rooms/101");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getRoomResponse.StatusCode);

        var updatedRoom = await getRoomResponse.Content.ReadFromJsonAsync<Room>();
        Assert.NotNull(updatedRoom);
        Assert.Equal(22.5, updatedRoom.TemperatureCelsius);
    }

    [Fact]
    public async Task SetRoomTemperature_ShouldReturnNotFound_WhenRoomDoesNotExist()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        var updateTempResponse = await client.PutAsJsonAsync("/api/rooms/999/temperature", 22.5);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, updateTempResponse.StatusCode);
    }

    [Fact]
    public async Task SetRoomTemperature_ShouldReturnBadRequest_WhenTemperatureIsInvalid()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        var updateTempResponse = await client.PutAsJsonAsync("/api/rooms/101/temperature", 100.0);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, updateTempResponse.StatusCode);

        // Act
        var getRoomResponse = await client.GetAsync("/api/rooms/101");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getRoomResponse.StatusCode);
        var updatedRoom = await getRoomResponse.Content.ReadFromJsonAsync<Room>();
        Assert.NotNull(updatedRoom);
        Assert.Null(updatedRoom.TemperatureCelsius);
    }

    [Fact]
    public async Task GetAverageRoomTemperature_ShouldReturnNull_WhenNoReadingsExist()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/rooms/average-temperature");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("null", content);
    }

    [Fact]
    public async Task GetAverageRoomTemperature_ShouldReturnAverage_WhenReadingsExist()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response101 = await client.PutAsJsonAsync("/api/rooms/101/temperature", 22);
        var response102 = await client.PutAsJsonAsync("/api/rooms/102/temperature", 24);
        var response103 = await client.PutAsJsonAsync("/api/rooms/103/temperature", 20);

        Assert.Equal(HttpStatusCode.NoContent, response101.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, response102.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, response103.StatusCode);

        // Act
        var response = await client.GetAsync("/api/rooms/average-temperature");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var averageTemp = await response.Content.ReadFromJsonAsync<double?>();
        Assert.Equal(22, averageTemp);
    }
}

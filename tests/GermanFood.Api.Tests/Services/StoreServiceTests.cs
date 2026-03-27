using FluentAssertions;
using GermanFood.Api.Services;
using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Shared.Models;
using GermanFood.Shared.DTOs;
using Moq;
using Xunit;

namespace GermanFood.Api.Tests.Services;

/// <summary>
/// Unit tests for <see cref="StoreService"/>.
/// Verifies text search, proximity sorting, and Haversine distance calculation.
/// </summary>
public class StoreServiceTests
{
    private readonly Mock<ICosmosRepository<Store>> _repoMock = new();
    private readonly StoreService _sut;

    public StoreServiceTests()
    {
        _sut = new StoreService(_repoMock.Object);
    }

    private static List<Store> GetSampleStores() => new()
    {
        new Store { Id = "s1", Name = "Store Berlin", City = "Berlin", Pincode = "10117", Latitude = 52.5200, Longitude = 13.4050 },
        new Store { Id = "s2", Name = "Store Munich", City = "Munich", Pincode = "80331", Latitude = 48.1351, Longitude = 11.5820 },
        new Store { Id = "s3", Name = "Store Hamburg", City = "Hamburg", Pincode = "20095", Latitude = 53.5753, Longitude = 10.0153 }
    };

    [Fact]
    public async Task SearchAsync_ReturnsAllStores_WhenQueryIsNull()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(GetSampleStores());

        // Act
        var result = (await _sut.SearchAsync()).ToList();

        // Assert
        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task SearchAsync_FiltersByCity_WhenQueryProvided()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(GetSampleStores());

        // Act
        var result = (await _sut.SearchAsync("Berlin")).ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].City.Should().Be("Berlin");
    }

    [Fact]
    public async Task SearchAsync_FiltersByPincode_WhenQueryProvided()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(GetSampleStores());

        // Act
        var result = (await _sut.SearchAsync("80331")).ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].City.Should().Be("Munich");
    }

    [Fact]
    public async Task SearchAsync_IsCaseInsensitive()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(GetSampleStores());

        // Act
        var result = (await _sut.SearchAsync("berlin")).ToList();

        // Assert
        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task SearchAsync_ReturnsEmpty_WhenNoMatch()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(GetSampleStores());

        // Act
        var result = await _sut.SearchAsync("NonExistentCity");

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetNearbyAsync_SortsByDistanceAscending()
    {
        // Arrange — user is near Berlin
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(GetSampleStores());

        // Act — user at Berlin coordinates
        var result = (await _sut.GetNearbyAsync(52.5200, 13.4050)).ToList();

        // Assert — Berlin should be first (distance ~0)
        result[0].City.Should().Be("Berlin");
        result[0].DistanceKm.Should().BeLessThan(5);
    }

    [Fact]
    public async Task GetNearbyAsync_PopulatesDistanceKm()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(GetSampleStores());

        // Act
        var result = await _sut.GetNearbyAsync(52.5200, 13.4050);

        // Assert — all stores should have DistanceKm populated
        result.Should().AllSatisfy(s => s.DistanceKm.Should().NotBeNull());
    }

    [Theory]
    [InlineData(52.5200, 13.4050, 52.5200, 13.4050, 0)]    // Same point
    [InlineData(51.5074, -0.1278, 48.8566, 2.3522, 343)]   // London to Paris ~343km
    public void CalculateHaversineDistanceKm_ReturnsCorrectDistance(
        double lat1, double lon1, double lat2, double lon2, double expectedKm)
    {
        var result = StoreService.CalculateHaversineDistanceKm(lat1, lon1, lat2, lon2);
        result.Should().BeApproximately(expectedKm, precision: 5);
    }
}

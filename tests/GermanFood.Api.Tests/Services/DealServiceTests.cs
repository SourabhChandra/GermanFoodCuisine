using FluentAssertions;
using GermanFood.Api.Services;
using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Shared.Models;
using GermanFood.Shared.DTOs;
using Moq;
using Xunit;

namespace GermanFood.Api.Tests.Services;

/// <summary>
/// Unit tests for <see cref="DealService"/>.
/// All Cosmos DB interactions are mocked via <see cref="ICosmosRepository{T}"/>.
/// </summary>
public class DealServiceTests
{
    private readonly Mock<ICosmosRepository<Deal>> _repoMock = new();
    private readonly DealService _sut;

    public DealServiceTests()
    {
        _sut = new DealService(_repoMock.Object);
    }

    [Fact]
    public async Task GetActiveDealsAsync_ReturnsActiveDealDtos_WhenDealsExist()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var deals = new List<Deal>
        {
            new() { Id = "d1", Title = "Deal A", Discount = "10% OFF", DiscountPercent = 10,
                    ValidFrom = now.AddDays(-1), ValidUntil = now.AddDays(5), IsActive = true, CtaLabel = "Order Now", CtaUrl = "/menu" },
            new() { Id = "d2", Title = "Deal B", Discount = "20% OFF", DiscountPercent = 20,
                    ValidFrom = now.AddDays(-2), ValidUntil = now.AddDays(3), IsActive = true, CtaLabel = "View", CtaUrl = "/menu" }
        };
        _repoMock.Setup(r => r.QueryAsync(It.IsAny<string>(), It.IsAny<Dictionary<string, object>>()))
                 .ReturnsAsync(deals);

        // Act
        var result = (await _sut.GetActiveDealsAsync()).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(d => d.Should().BeOfType<DealDto>());
        result[0].Title.Should().Be("Deal B"); // sorted by ValidUntil ascending
    }

    [Fact]
    public async Task GetActiveDealsAsync_ReturnsEmpty_WhenNoDealsExist()
    {
        // Arrange
        _repoMock.Setup(r => r.QueryAsync(It.IsAny<string>(), It.IsAny<Dictionary<string, object>>()))
                 .ReturnsAsync(new List<Deal>());

        // Act
        var result = await _sut.GetActiveDealsAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDealDto_WhenDealExists()
    {
        // Arrange
        var deal = new Deal { Id = "d1", Title = "Hot Deal", Discount = "25% OFF", DiscountPercent = 25, CtaLabel = "Order", CtaUrl = "/menu" };
        _repoMock.Setup(r => r.GetByIdAsync("d1", "deal")).ReturnsAsync(deal);

        // Act
        var result = await _sut.GetByIdAsync("d1");

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be("d1");
        result.Title.Should().Be("Hot Deal");
        result.DiscountPercent.Should().Be(25);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenDealDoesNotExist()
    {
        // Arrange
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<string>(), "deal")).ReturnsAsync((Deal?)null);

        // Act
        var result = await _sut.GetByIdAsync("nonexistent");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetActiveDealsAsync_OrdersByValidUntilAscending()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var deals = new List<Deal>
        {
            new() { Id = "d1", ValidUntil = now.AddDays(10), ValidFrom = now.AddDays(-1), IsActive = true },
            new() { Id = "d2", ValidUntil = now.AddDays(2), ValidFrom = now.AddDays(-1), IsActive = true },
            new() { Id = "d3", ValidUntil = now.AddDays(5), ValidFrom = now.AddDays(-1), IsActive = true }
        };
        _repoMock.Setup(r => r.QueryAsync(It.IsAny<string>(), It.IsAny<Dictionary<string, object>>()))
                 .ReturnsAsync(deals);

        // Act
        var result = (await _sut.GetActiveDealsAsync()).ToList();

        // Assert
        result[0].Id.Should().Be("d2");
        result[1].Id.Should().Be("d3");
        result[2].Id.Should().Be("d1");
    }
}

using FluentAssertions;
using GermanFood.Api.Controllers;
using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace GermanFood.Api.Tests.Controllers;

/// <summary>
/// Unit tests for <see cref="DealsController"/>.
/// Verifies response types, status codes, and service delegation.
/// </summary>
public class DealsControllerTests
{
    private readonly Mock<IDealService> _serviceMock = new();
    private readonly DealsController _sut;

    public DealsControllerTests()
    {
        _sut = new DealsController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetActiveDeals_Returns200_WithDealList()
    {
        // Arrange
        var deals = new List<DealDto>
        {
            new() { Id = "d1", Title = "Deal 1", Discount = "10% OFF" },
            new() { Id = "d2", Title = "Deal 2", Discount = "20% OFF" }
        };
        _serviceMock.Setup(s => s.GetActiveDealsAsync()).ReturnsAsync(deals);

        // Act
        var result = await _sut.GetActiveDeals();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.StatusCode.Should().Be(200);
        var returnedDeals = okResult.Value.Should().BeAssignableTo<IEnumerable<DealDto>>().Subject;
        returnedDeals.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetActiveDeals_Returns200_WithEmptyList_WhenNoDeals()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetActiveDealsAsync()).ReturnsAsync(new List<DealDto>());

        // Act
        var result = await _sut.GetActiveDeals();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetById_Returns200_WhenDealExists()
    {
        // Arrange
        var deal = new DealDto { Id = "d1", Title = "Test Deal" };
        _serviceMock.Setup(s => s.GetByIdAsync("d1")).ReturnsAsync(deal);

        // Act
        var result = await _sut.GetById("d1");

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedDeal = okResult.Value.Should().BeOfType<DealDto>().Subject;
        returnedDeal.Id.Should().Be("d1");
    }

    [Fact]
    public async Task GetById_Returns404_WhenDealNotFound()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync("missing")).ReturnsAsync((DealDto?)null);

        // Act
        var result = await _sut.GetById("missing");

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>()
              .Which.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task GetActiveDeals_CallsServiceOnce()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetActiveDealsAsync()).ReturnsAsync(new List<DealDto>());

        // Act
        await _sut.GetActiveDeals();

        // Assert
        _serviceMock.Verify(s => s.GetActiveDealsAsync(), Times.Once);
    }
}

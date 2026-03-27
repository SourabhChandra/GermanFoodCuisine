using FluentAssertions;
using GermanFood.Api.Controllers;
using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace GermanFood.Api.Tests.Controllers;

/// <summary>
/// Unit tests for <see cref="StoresController"/>.
/// Verifies HTTP responses for search, proximity, and single-store lookup.
/// </summary>
public class StoresControllerTests
{
    private readonly Mock<IStoreService> _storeServiceMock = new();
    private readonly StoresController _sut;

    public StoresControllerTests()
    {
        _sut = new StoresController(_storeServiceMock.Object);
    }

    // ─── Helper ─────────────────────────────────────────────────────────────

    private static List<StoreDto> SampleStores() =>
    [
        new() { Id = "s1", Name = "Zum Goldenen Bären", City = "Berlin",  Pincode = "10117", Latitude = 52.517, Longitude = 13.389 },
        new() { Id = "s2", Name = "Bayrischer Hof",     City = "Munich",  Pincode = "80333", Latitude = 48.138, Longitude = 11.576 },
        new() { Id = "s3", Name = "Alster Fisch",       City = "Hamburg", Pincode = "20095", Latitude = 53.551, Longitude = 9.994  }
    ];

    // ─── Search ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Search_WithNoQuery_Returns200WithAllStores()
    {
        _storeServiceMock.Setup(s => s.SearchAsync(null)).ReturnsAsync(SampleStores());

        var result = await _sut.Search(null);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        ok.Value.Should().BeAssignableTo<IEnumerable<StoreDto>>().Which.Should().HaveCount(3);
    }

    [Fact]
    public async Task Search_WithCityQuery_Returns200WithMatchingStores()
    {
        var berlinStores = SampleStores().Where(s => s.City == "Berlin").ToList();
        _storeServiceMock.Setup(s => s.SearchAsync("Berlin")).ReturnsAsync(berlinStores);

        var result = await _sut.Search("Berlin");

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeAssignableTo<IEnumerable<StoreDto>>().Which
            .Should().HaveCount(1).And.OnlyContain(s => s.City == "Berlin");
    }

    [Fact]
    public async Task Search_WithNoMatch_Returns200WithEmptyList()
    {
        _storeServiceMock.Setup(s => s.SearchAsync("Timbuktu")).ReturnsAsync([]);

        var result = await _sut.Search("Timbuktu");

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeAssignableTo<IEnumerable<StoreDto>>().Which.Should().BeEmpty();
    }

    [Fact]
    public async Task Search_CallsServiceExactlyOnce()
    {
        _storeServiceMock.Setup(s => s.SearchAsync(It.IsAny<string?>())).ReturnsAsync([]);

        await _sut.Search("test");

        _storeServiceMock.Verify(s => s.SearchAsync("test"), Times.Once);
    }

    // ─── GetNearby ───────────────────────────────────────────────────────────

    [Fact]
    public async Task GetNearby_WithValidCoords_Returns200WithStores()
    {
        var nearbyStores = SampleStores();
        nearbyStores[0].DistanceKm = 1.2;
        nearbyStores[1].DistanceKm = 5.4;
        nearbyStores[2].DistanceKm = 12.1;
        _storeServiceMock.Setup(s => s.GetNearbyAsync(52.5, 13.4)).ReturnsAsync(nearbyStores);

        var result = await _sut.GetNearby(52.5, 13.4);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        ok.Value.Should().BeAssignableTo<IEnumerable<StoreDto>>().Which.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetNearby_WithLatitudeTooHigh_Returns400()
    {
        var result = await _sut.GetNearby(91.0, 0.0);

        result.Result.Should().BeOfType<BadRequestObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task GetNearby_WithLatitudeTooLow_Returns400()
    {
        var result = await _sut.GetNearby(-91.0, 0.0);

        result.Result.Should().BeOfType<BadRequestObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task GetNearby_WithLongitudeOutOfRange_Returns400()
    {
        var result = await _sut.GetNearby(0.0, 181.0);

        result.Result.Should().BeOfType<BadRequestObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task GetNearby_WithValidCoords_DoesNotCallServiceForInvalidRange()
    {
        await _sut.GetNearby(200.0, 0.0);

        _storeServiceMock.Verify(s => s.GetNearbyAsync(It.IsAny<double>(), It.IsAny<double>()), Times.Never);
    }

    // ─── GetById ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_WhenStoreExists_Returns200()
    {
        var store = SampleStores().First();
        _storeServiceMock.Setup(s => s.GetByIdAsync("s1")).ReturnsAsync(store);

        var result = await _sut.GetById("s1");

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        ok.Value.Should().BeEquivalentTo(store);
    }

    [Fact]
    public async Task GetById_WhenStoreNotFound_Returns404()
    {
        _storeServiceMock.Setup(s => s.GetByIdAsync("missing")).ReturnsAsync((StoreDto?)null);

        var result = await _sut.GetById("missing");

        result.Result.Should().BeOfType<NotFoundObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }
}

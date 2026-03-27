using FluentAssertions;
using GermanFood.Api.Controllers;
using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace GermanFood.Api.Tests.Controllers;

/// <summary>
/// Unit tests for <see cref="DishesController"/>.
/// Verifies HTTP responses for all endpoint scenarios.
/// </summary>
public class DishesControllerTests
{
    private readonly Mock<IDishService> _dishServiceMock = new();
    private readonly DishesController _sut;

    public DishesControllerTests()
    {
        _sut = new DishesController(_dishServiceMock.Object);
    }

    // ─── Helper ─────────────────────────────────────────────────────────────

    private static List<DishDto> SampleDishes() =>
    [
        new() { Id = "d1", Name = "Lentil Soup",        Category = DishCategory.Soups,      Price = 5.99m },
        new() { Id = "d2", Name = "Sauerbraten",         Category = DishCategory.MainCourse, Price = 14.50m },
        new() { Id = "d3", Name = "Black Forest Cake",   Category = DishCategory.Sweet,      Price = 4.99m }
    ];

    // ─── GetAll ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_WithoutCategory_Returns200WithAllDishes()
    {
        _dishServiceMock.Setup(s => s.GetAllAsync(null)).ReturnsAsync(SampleDishes());

        var result = await _sut.GetAll(null);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        var dishes = ok.Value.Should().BeAssignableTo<IEnumerable<DishDto>>().Subject;
        dishes.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetAll_WithCategoryFilter_Returns200WithFilteredDishes()
    {
        var soups = SampleDishes().Where(d => d.Category == DishCategory.Soups).ToList();
        _dishServiceMock.Setup(s => s.GetAllAsync(DishCategory.Soups)).ReturnsAsync(soups);

        var result = await _sut.GetAll(DishCategory.Soups);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var dishes = ok.Value.Should().BeAssignableTo<IEnumerable<DishDto>>().Subject;
        dishes.Should().HaveCount(1).And.OnlyContain(d => d.Category == DishCategory.Soups);
    }

    [Fact]
    public async Task GetAll_WhenNoDishes_Returns200WithEmptyList()
    {
        _dishServiceMock.Setup(s => s.GetAllAsync(null)).ReturnsAsync([]);

        var result = await _sut.GetAll(null);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeAssignableTo<IEnumerable<DishDto>>().Which.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_CallsServiceExactlyOnce()
    {
        _dishServiceMock.Setup(s => s.GetAllAsync(null)).ReturnsAsync([]);

        await _sut.GetAll(null);

        _dishServiceMock.Verify(s => s.GetAllAsync(null), Times.Once);
    }

    // ─── GetFeatured ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetFeatured_Returns200WithFeaturedDishes()
    {
        var featured = SampleDishes().Take(2).ToList();
        featured.ForEach(d => d.IsFeatured = true);
        _dishServiceMock.Setup(s => s.GetFeaturedAsync()).ReturnsAsync(featured);

        var result = await _sut.GetFeatured();

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        ok.Value.Should().BeAssignableTo<IEnumerable<DishDto>>().Which.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetFeatured_WhenNoFeaturedDishes_Returns200WithEmptyList()
    {
        _dishServiceMock.Setup(s => s.GetFeaturedAsync()).ReturnsAsync([]);

        var result = await _sut.GetFeatured();

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeAssignableTo<IEnumerable<DishDto>>().Which.Should().BeEmpty();
    }

    // ─── GetById ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_WhenDishExists_Returns200WithDish()
    {
        var dish = SampleDishes().First();
        _dishServiceMock.Setup(s => s.GetByIdAsync("d1")).ReturnsAsync(dish);

        var result = await _sut.GetById("d1");

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        ok.Value.Should().BeEquivalentTo(dish);
    }

    [Fact]
    public async Task GetById_WhenDishNotFound_Returns404()
    {
        _dishServiceMock.Setup(s => s.GetByIdAsync("nonexistent")).ReturnsAsync((DishDto?)null);

        var result = await _sut.GetById("nonexistent");

        result.Result.Should().BeOfType<NotFoundObjectResult>()
            .Which.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }
}

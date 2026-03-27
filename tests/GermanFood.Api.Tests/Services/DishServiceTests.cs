using FluentAssertions;
using GermanFood.Api.Services;
using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Shared.Models;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Enums;
using Moq;
using Xunit;

namespace GermanFood.Api.Tests.Services;

/// <summary>
/// Unit tests for <see cref="DishService"/>.
/// Verifies category filtering, featured retrieval, and DTO mapping.
/// </summary>
public class DishServiceTests
{
    private readonly Mock<ICosmosRepository<Dish>> _repoMock = new();
    private readonly DishService _sut;

    public DishServiceTests()
    {
        _sut = new DishService(_repoMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllDishes_WhenNoCategoryFilter()
    {
        // Arrange
        var dishes = new List<Dish>
        {
            new() { Id = "d1", Name = "Schnitzel", Category = DishCategory.MainCourse, IsAvailable = true, PartitionKey = "MainCourse" },
            new() { Id = "d2", Name = "Linsensuppe", Category = DishCategory.Soups, IsAvailable = true, PartitionKey = "Soups" }
        };
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(dishes);

        // Act
        var result = (await _sut.GetAllAsync()).ToList();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_FiltersByCategory_WhenCategoryProvided()
    {
        // Arrange
        var dishes = new List<Dish>
        {
            new() { Id = "d1", Name = "Schnitzel", Category = DishCategory.MainCourse, IsAvailable = true }
        };
        _repoMock.Setup(r => r.QueryAsync(It.IsAny<string>(), It.IsAny<Dictionary<string, object>>()))
                 .ReturnsAsync(dishes);

        // Act
        var result = (await _sut.GetAllAsync(DishCategory.MainCourse)).ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].Category.Should().Be(DishCategory.MainCourse);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmpty_WhenNoDishesExist()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(new List<Dish>());

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetFeaturedAsync_ReturnsOnlyFeaturedDishes()
    {
        // Arrange
        var dishes = new List<Dish>
        {
            new() { Id = "d1", Name = "Featured Dish", IsFeatured = true, IsAvailable = true }
        };
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(dishes);

        // Act
        var result = (await _sut.GetFeaturedAsync()).ToList();

        // Assert
        result.Should().HaveCount(1);
        result[0].IsFeatured.Should().BeTrue();
    }

    [Fact]
    public async Task GetAllAsync_MapsDtoPropertiesCorrectly()
    {
        // Arrange
        var dish = new Dish
        {
            Id = "d1",
            Name = "Sauerbraten",
            NameGerman = "Sauerbraten",
            Description = "A slow-roasted beef",
            Price = 21.50m,
            ImageUrl = "https://example.com/img.jpg",
            Category = DishCategory.MainCourse,
            Allergens = new List<string> { "Gluten" },
            Ingredients = new List<string> { "Beef", "Red wine" },
            Rating = 4.9,
            ReviewCount = 200,
            IsAvailable = true,
            IsFeatured = true,
            PrepTimeMinutes = 45,
            Calories = 750
        };
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(new List<Dish> { dish });

        // Act
        var result = (await _sut.GetAllAsync()).First();

        // Assert
        result.Id.Should().Be("d1");
        result.Name.Should().Be("Sauerbraten");
        result.Price.Should().Be(21.50m);
        result.Category.Should().Be(DishCategory.MainCourse);
        result.Allergens.Should().ContainSingle("Gluten");
        result.Rating.Should().Be(4.9);
        result.PrepTimeMinutes.Should().Be(45);
    }
}

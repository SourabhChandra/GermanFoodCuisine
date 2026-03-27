using Bunit;
using FluentAssertions;
using GermanFood.Client.Components.Menu;
using GermanFood.Client.Services;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using Xunit;

namespace GermanFood.Client.Tests.Components;

/// <summary>
/// bUnit tests for the <see cref="DishCard"/> Blazor component.
/// Verifies dish data rendering, category badge, and Add-to-Cart callback.
/// </summary>
public class DishCardTests : TestContext
{
    private readonly Mock<IJSRuntime> _jsRuntimeMock = new();

    public DishCardTests()
    {
        // Register a mock CartService — DishCard injects it for AddToCart
        var cartServiceMock = new Mock<CartService>(_jsRuntimeMock.Object);
        Services.AddScoped(_ => cartServiceMock.Object);
    }

    private static DishDto SampleDish() => new()
    {
        Id = "dish1",
        Name = "Wiener Schnitzel",
        NameGerman = "Wiener Schnitzel",
        Category = DishCategory.MainCourse,
        Description = "Classic breaded veal escalope, served with lemon and potato salad.",
        Price = 18.50m,
        Rating = 4.5,
        ReviewCount = 82,
        IsAvailable = true,
        IsFeatured = true,
        ImageUrl = "https://example.com/schnitzel.jpg"
    };

    [Fact]
    public void DishCard_RendersDishName()
    {
        var cut = RenderComponent<DishCard>(p => p.Add(c => c.Dish, SampleDish()));

        cut.Markup.Should().Contain("Wiener Schnitzel");
    }

    [Fact]
    public void DishCard_RendersPrice()
    {
        var cut = RenderComponent<DishCard>(p => p.Add(c => c.Dish, SampleDish()));

        cut.Markup.Should().Contain("18.50");
    }

    [Fact]
    public void DishCard_RendersCategoryBadge()
    {
        var cut = RenderComponent<DishCard>(p => p.Add(c => c.Dish, SampleDish()));

        cut.Markup.Should().Contain("Main Course");
    }

    [Fact]
    public void DishCard_RendersAddToCartButton()
    {
        var cut = RenderComponent<DishCard>(p => p.Add(c => c.Dish, SampleDish()));

        cut.Find("button[aria-label*='Add']").Should().NotBeNull();
    }

    [Fact]
    public void DishCard_AddToCartButton_IsDisabled_WhenDishNotAvailable()
    {
        var dish = SampleDish();
        dish.IsAvailable = false;

        var cut = RenderComponent<DishCard>(p => p.Add(c => c.Dish, dish));

        cut.Find("button[aria-label*='Add']").GetAttribute("disabled").Should().NotBeNull();
    }

    [Fact]
    public void DishCard_ShowsUnavailableOverlay_WhenIsAvailableFalse()
    {
        var dish = SampleDish();
        dish.IsAvailable = false;

        var cut = RenderComponent<DishCard>(p => p.Add(c => c.Dish, dish));

        cut.Markup.Should().Contain("Unavailable");
    }

    [Fact]
    public void DishCard_DoesNotShowUnavailableOverlay_WhenIsAvailableTrue()
    {
        var cut = RenderComponent<DishCard>(p => p.Add(c => c.Dish, SampleDish()));

        cut.Markup.Should().NotContain("Unavailable");
    }

    [Fact]
    public async Task DishCard_InvokesOnViewDetails_WhenCardIsClicked()
    {
        DishDto? receivedDish = null;
        var cut = RenderComponent<DishCard>(p =>
        {
            p.Add(c => c.Dish, SampleDish());
            p.Add(c => c.OnViewDetails, EventCallback.Factory.Create<DishDto>(this, d => receivedDish = d));
        });

        await cut.Find("[role='button']").ClickAsync(new());

        receivedDish.Should().NotBeNull();
        receivedDish!.Id.Should().Be("dish1");
    }
}

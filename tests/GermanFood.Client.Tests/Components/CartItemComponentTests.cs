using Bunit;
using FluentAssertions;
using GermanFood.Client.Components.Cart;
using GermanFood.Shared.Models;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace GermanFood.Client.Tests.Components;

/// <summary>
/// bUnit tests for the <see cref="CartItemComponent"/> Blazor component.
/// Verifies rendering, quantity controls, and remove callback.
/// </summary>
public class CartItemComponentTests : TestContext
{
    private static CartItem SampleCartItem() => new()
    {
        DishId = "dish1",
        DishName = "Wiener Schnitzel",
        ImageUrl = "https://example.com/schnitzel.jpg",
        UnitPrice = 12.50m,
        Quantity = 2
    };

    [Fact]
    public void CartItemComponent_RendersDishName()
    {
        var cut = RenderComponent<CartItemComponent>(p => p.Add(c => c.Item, SampleCartItem()));

        cut.Markup.Should().Contain("Wiener Schnitzel");
    }

    [Fact]
    public void CartItemComponent_RendersUnitPrice()
    {
        var cut = RenderComponent<CartItemComponent>(p => p.Add(c => c.Item, SampleCartItem()));

        cut.Markup.Should().Contain("12.50");
    }

    [Fact]
    public void CartItemComponent_RendersLineTotal()
    {
        var cut = RenderComponent<CartItemComponent>(p => p.Add(c => c.Item, SampleCartItem()));

        // LineTotal = 12.50 * 2 = 25.00
        cut.Markup.Should().Contain("25.00");
    }

    [Fact]
    public void CartItemComponent_RendersQuantity()
    {
        var cut = RenderComponent<CartItemComponent>(p => p.Add(c => c.Item, SampleCartItem()));

        cut.Markup.Should().Contain("2");
    }

    [Fact]
    public async Task CartItemComponent_InvokesOnRemove_WhenRemoveButtonClicked()
    {
        string? removedId = null;
        var cut = RenderComponent<CartItemComponent>(p =>
        {
            p.Add(c => c.Item, SampleCartItem());
            p.Add(c => c.OnRemove, EventCallback.Factory.Create<string>(this, id => removedId = id));
        });

        // The remove button has aria-label "Remove ... from cart"
        var removeBtn = cut.Find("button[aria-label*='Remove']");
        await removeBtn.ClickAsync(new());

        removedId.Should().Be("dish1");
    }

    [Fact]
    public async Task CartItemComponent_InvokesOnQuantityChange_WhenIncrementClicked()
    {
        (string id, int qty) change = default;
        var cut = RenderComponent<CartItemComponent>(p =>
        {
            p.Add(c => c.Item, SampleCartItem());
            p.Add(c => c.OnQuantityChange, EventCallback.Factory.Create<(string, int)>(this, t => change = t));
        });

        var incrementBtn = cut.Find("button[aria-label*='Increase quantity']");
        await incrementBtn.ClickAsync(new());

        change.id.Should().Be("dish1");
        change.qty.Should().Be(3); // 2 + 1
    }

    [Fact]
    public async Task CartItemComponent_InvokesOnQuantityChange_WhenDecrementClicked_AndQtyAbove1()
    {
        (string id, int qty) change = default;
        var cut = RenderComponent<CartItemComponent>(p =>
        {
            p.Add(c => c.Item, SampleCartItem());
            p.Add(c => c.OnQuantityChange, EventCallback.Factory.Create<(string, int)>(this, t => change = t));
        });

        var decrementBtn = cut.Find("button[aria-label*='Decrease quantity']");
        await decrementBtn.ClickAsync(new());

        change.id.Should().Be("dish1");
        change.qty.Should().Be(1); // 2 - 1
    }

    [Fact]
    public async Task CartItemComponent_InvokesOnRemove_WhenDecrementClickedAtQty1()
    {
        string? removedId = null;
        var item = SampleCartItem();
        item.Quantity = 1;

        var cut = RenderComponent<CartItemComponent>(p =>
        {
            p.Add(c => c.Item, item);
            p.Add(c => c.OnRemove, EventCallback.Factory.Create<string>(this, id => removedId = id));
        });

        var decrementBtn = cut.Find("button[aria-label*='Decrease quantity']");
        await decrementBtn.ClickAsync(new());

        removedId.Should().Be("dish1");
    }
}

using Bunit;
using FluentAssertions;
using GermanFood.Client.Components.Deals;
using GermanFood.Client.Services.ApiClients;
using GermanFood.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http;
using Xunit;

namespace GermanFood.Client.Tests.Components;

/// <summary>
/// bUnit tests for the <see cref="DealCard"/> Blazor component.
/// Verifies rendering of deal data, countdown timer, and badge display.
/// </summary>
public class DealCardTests : TestContext
{
    public DealCardTests()
    {
        // Provide a CouponApiClient backed by a handler that returns null for all coupon calls.
        var handler = new StaticJsonHttpMessageHandler("null");
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://localhost:7001") };
        Services.AddSingleton(new CouponApiClient(httpClient));
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    /// <summary>Simple stub handler that always returns a fixed JSON body with HTTP 200.</summary>
    private sealed class StaticJsonHttpMessageHandler(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }

    [Fact]
    public void DealCard_RendersTitle_WhenDealProvided()
    {
        // Arrange
        var deal = new DealDto
        {
            Id = "d1",
            Title = "Oktoberfest Special",
            Description = "Great deal!",
            Discount = "20% OFF",
            DiscountPercent = 20,
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(5),
            CtaLabel = "Order Now",
            CtaUrl = "/menu",
            IsActive = true
        };

        // Act
        var cut = RenderComponent<DealCard>(p => p.Add(c => c.Deal, deal));

        // Assert
        cut.Find("h5").TextContent.Should().Contain("Oktoberfest Special");
    }

    [Fact]
    public void DealCard_RendersDiscount_InBadge()
    {
        // Arrange
        var deal = new DealDto
        {
            Id = "d1",
            Title = "Deal",
            Discount = "25% OFF",
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(5),
            CtaLabel = "Order Now",
            CtaUrl = "/menu"
        };

        // Act
        var cut = RenderComponent<DealCard>(p => p.Add(c => c.Deal, deal));

        // Assert — discount badge should be present
        cut.Markup.Should().Contain("25% OFF");
    }

    [Fact]
    public void DealCard_ShowsCtaButton_WithCorrectLabelAndHref()
    {
        // Arrange
        var deal = new DealDto
        {
            Id = "d1",
            Title = "Test Deal",
            CtaLabel = "View Menu",
            CtaUrl = "/menu",
            Discount = "10% OFF",
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(5)
        };

        // Act
        var cut = RenderComponent<DealCard>(p => p.Add(c => c.Deal, deal));

        // Assert
        var ctaButton = cut.Find("a.btn");
        ctaButton.TextContent.Should().Contain("View Menu");
        ctaButton.GetAttribute("href").Should().Be("/menu");
    }

    [Fact]
    public void DealCard_ShowsBadge_WhenBadgeIsHot()
    {
        // Arrange
        var deal = new DealDto
        {
            Id = "d1",
            Title = "Hot Deal",
            Badge = "HOT",
            Discount = "30% OFF",
            CtaLabel = "Order",
            CtaUrl = "/menu",
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(5)
        };

        // Act
        var cut = RenderComponent<DealCard>(p => p.Add(c => c.Deal, deal));

        // Assert
        cut.Markup.Should().Contain("HOT");
        cut.Markup.Should().Contain("bg-danger");
    }

    [Fact]
    public void DealCard_ShowsDescription_WhenProvided()
    {
        // Arrange
        var deal = new DealDto
        {
            Id = "d1",
            Title = "Deal",
            Description = "A wonderful Oktoberfest special offer",
            Discount = "10% OFF",
            CtaLabel = "Order",
            CtaUrl = "/menu",
            ValidFrom = DateTime.UtcNow.AddDays(-1),
            ValidUntil = DateTime.UtcNow.AddDays(5)
        };

        // Act
        var cut = RenderComponent<DealCard>(p => p.Add(c => c.Deal, deal));

        // Assert
        cut.Markup.Should().Contain("A wonderful Oktoberfest special offer");
    }
}

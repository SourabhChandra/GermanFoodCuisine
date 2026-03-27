using Bunit;
using FluentAssertions;
using GermanFood.Client.Components.Stores;
using GermanFood.Shared.DTOs;
using Xunit;

namespace GermanFood.Client.Tests.Components;

/// <summary>
/// bUnit tests for the <see cref="StoreCard"/> Blazor component.
/// Verifies that store information renders correctly.
/// </summary>
public class StoreCardTests : TestContext
{
    private static StoreDto GetSampleStore() => new()
    {
        Id = "s1",
        Name = "Zum Goldenen Bären",
        Address = "Unter den Linden 12",
        City = "Berlin",
        Pincode = "10117",
        Phone = "+49 30 1234 5678",
        Timings = "Mon–Fri: 11:00–23:00",
        Latitude = 52.517,
        Longitude = 13.389,
        ImageUrl = "https://example.com/store.jpg"
    };

    [Fact]
    public void StoreCard_RendersStoreName()
    {
        var cut = RenderComponent<StoreCard>(p => p.Add(c => c.Store, GetSampleStore()));
        cut.Markup.Should().Contain("Zum Goldenen Bären");
    }

    [Fact]
    public void StoreCard_RendersAddress()
    {
        var cut = RenderComponent<StoreCard>(p => p.Add(c => c.Store, GetSampleStore()));
        cut.Markup.Should().Contain("Unter den Linden 12");
        cut.Markup.Should().Contain("Berlin");
        cut.Markup.Should().Contain("10117");
    }

    [Fact]
    public void StoreCard_RendersPhone_WithTelLink()
    {
        var cut = RenderComponent<StoreCard>(p => p.Add(c => c.Store, GetSampleStore()));
        cut.Markup.Should().Contain("+49 30 1234 5678");
        cut.Markup.Should().Contain("tel:");
    }

    [Fact]
    public void StoreCard_RendersTimings()
    {
        var cut = RenderComponent<StoreCard>(p => p.Add(c => c.Store, GetSampleStore()));
        cut.Markup.Should().Contain("Mon–Fri: 11:00–23:00");
    }

    [Fact]
    public void StoreCard_RendersGetDirectionsLink()
    {
        var cut = RenderComponent<StoreCard>(p => p.Add(c => c.Store, GetSampleStore()));
        cut.Markup.Should().Contain("Get Directions");
        cut.Markup.Should().Contain("maps.google.com");
    }

    [Fact]
    public void StoreCard_ShowsDistanceBadge_WhenDistanceKmProvided()
    {
        var store = GetSampleStore();
        store.DistanceKm = 2.4;

        var cut = RenderComponent<StoreCard>(p => p.Add(c => c.Store, store));

        cut.Markup.Should().Contain("2.4 km");
    }

    [Fact]
    public void StoreCard_ShowsMetres_WhenDistanceLessThan1Km()
    {
        var store = GetSampleStore();
        store.DistanceKm = 0.65;

        var cut = RenderComponent<StoreCard>(p => p.Add(c => c.Store, store));

        cut.Markup.Should().Contain("650 m");
    }

    [Fact]
    public void StoreCard_NoDistanceBadge_WhenDistanceIsNull()
    {
        var store = GetSampleStore();
        store.DistanceKm = null;

        var cut = RenderComponent<StoreCard>(p => p.Add(c => c.Store, store));

        cut.Markup.Should().NotContain("bi-geo-alt me-1");
    }
}

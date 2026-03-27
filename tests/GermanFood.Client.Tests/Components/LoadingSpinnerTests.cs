using Bunit;
using FluentAssertions;
using GermanFood.Client.Components.Shared;
using Xunit;

namespace GermanFood.Client.Tests.Components;

/// <summary>
/// bUnit tests for the <see cref="LoadingSpinner"/> Blazor component.
/// Verifies spinner rendering with default and custom messages.
/// </summary>
public class LoadingSpinnerTests : TestContext
{
    [Fact]
    public void LoadingSpinner_RendersDefaultMessage()
    {
        var cut = RenderComponent<LoadingSpinner>();

        cut.Markup.Should().Contain("Loading...");
    }

    [Fact]
    public void LoadingSpinner_RendersCustomMessage_WhenMessageParamProvided()
    {
        var cut = RenderComponent<LoadingSpinner>(p => p.Add(c => c.Message, "Fetching dishes..."));

        cut.Markup.Should().Contain("Fetching dishes...");
    }

    [Fact]
    public void LoadingSpinner_HasSpinnerBorderClass()
    {
        var cut = RenderComponent<LoadingSpinner>();

        cut.Markup.Should().Contain("spinner-border");
    }

    [Fact]
    public void LoadingSpinner_HasRoleStatus_ForAccessibility()
    {
        var cut = RenderComponent<LoadingSpinner>();

        cut.Find("[role='status']").Should().NotBeNull();
    }

    [Fact]
    public void LoadingSpinner_RendersVisuallyHiddenSpan()
    {
        var cut = RenderComponent<LoadingSpinner>();

        cut.Markup.Should().Contain("visually-hidden");
    }
}

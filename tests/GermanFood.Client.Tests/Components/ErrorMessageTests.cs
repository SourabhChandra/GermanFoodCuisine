using Bunit;
using FluentAssertions;
using GermanFood.Client.Components.Shared;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace GermanFood.Client.Tests.Components;

/// <summary>
/// bUnit tests for the <see cref="ErrorMessage"/> Blazor component.
/// Verifies error display and retry button behaviour.
/// </summary>
public class ErrorMessageTests : TestContext
{
    [Fact]
    public void ErrorMessage_RendersDefaultMessage()
    {
        var cut = RenderComponent<ErrorMessage>();

        cut.Markup.Should().Contain("An unexpected error occurred");
    }

    [Fact]
    public void ErrorMessage_RendersCustomMessage_WhenMessageParamProvided()
    {
        var cut = RenderComponent<ErrorMessage>(p => p.Add(c => c.Message, "Network failure."));

        cut.Markup.Should().Contain("Network failure.");
    }

    [Fact]
    public void ErrorMessage_HasAlertDangerClass()
    {
        var cut = RenderComponent<ErrorMessage>();

        cut.Markup.Should().Contain("alert-danger");
    }

    [Fact]
    public void ErrorMessage_HasRoleAlert_ForAccessibility()
    {
        var cut = RenderComponent<ErrorMessage>();

        cut.Find("[role='alert']").Should().NotBeNull();
    }

    [Fact]
    public void ErrorMessage_DoesNotRenderRetryButton_WhenOnRetryNotProvided()
    {
        var cut = RenderComponent<ErrorMessage>(p => p.Add(c => c.Message, "Error!"));

        cut.Markup.Should().NotContain("Retry");
    }

    [Fact]
    public void ErrorMessage_RendersRetryButton_WhenOnRetryCallbackProvided()
    {
        var cut = RenderComponent<ErrorMessage>(p =>
        {
            p.Add(c => c.Message, "Error!");
            p.Add(c => c.OnRetry, EventCallback.Factory.Create(this, () => { }));
        });

        cut.Markup.Should().Contain("Retry");
    }

    [Fact]
    public async Task ErrorMessage_InvokesRetryCallback_WhenRetryButtonClicked()
    {
        var retryInvoked = false;
        var cut = RenderComponent<ErrorMessage>(p =>
        {
            p.Add(c => c.Message, "Error!");
            p.Add(c => c.OnRetry, EventCallback.Factory.Create(this, () => { retryInvoked = true; }));
        });

        await cut.Find("button").ClickAsync(new());

        retryInvoked.Should().BeTrue();
    }
}

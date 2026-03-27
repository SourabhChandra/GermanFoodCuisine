using FluentAssertions;
using GermanFood.Api.Services;
using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Shared.Models;
using GermanFood.Shared.DTOs;
using Moq;
using Xunit;

namespace GermanFood.Api.Tests.Services;

/// <summary>
/// Unit tests for <see cref="FeedbackService"/>.
/// Verifies feedback creation, retrieval, and email masking logic.
/// </summary>
public class FeedbackServiceTests
{
    private readonly Mock<ICosmosRepository<Feedback>> _repoMock = new();
    private readonly FeedbackService _sut;

    public FeedbackServiceTests()
    {
        _sut = new FeedbackService(_repoMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPublishedFeedbackDtos()
    {
        // Arrange
        var feedbacks = new List<Feedback>
        {
            new() { Id = "f1", CustomerName = "Anna", Email = "anna@example.com", Rating = 5,
                    Category = "Service", Message = "Excellent!", SubmittedAt = DateTime.UtcNow, IsPublished = true },
            new() { Id = "f2", CustomerName = "Bob", Email = "bob@test.com", Rating = 4,
                    Category = "Food Quality", Message = "Very good!", SubmittedAt = DateTime.UtcNow.AddHours(-1), IsPublished = true }
        };
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(feedbacks);

        // Act
        var result = (await _sut.GetAllAsync()).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(f => f.Should().BeOfType<FeedbackDto>());
    }

    [Fact]
    public async Task GetAllAsync_MasksEmailAddresses()
    {
        // Arrange
        var feedbacks = new List<Feedback>
        {
            new() { Id = "f1", CustomerName = "Anna", Email = "anna@example.com",
                    Rating = 5, Category = "General", Message = "Great!", SubmittedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(feedbacks);

        // Act
        var result = (await _sut.GetAllAsync()).First();

        // Assert
        result.MaskedEmail.Should().Be("a***@example.com");
        result.MaskedEmail.Should().NotBe("anna@example.com");
    }

    [Fact]
    public async Task CreateAsync_SavesFeedbackAndReturnsDto()
    {
        // Arrange
        var request = new CreateFeedbackRequest
        {
            CustomerName = "Thomas",
            Email = "thomas@example.com",
            Rating = 5,
            Category = "Food Quality",
            Message = "Absolutely wonderful experience!"
        };
        _repoMock.Setup(r => r.UpsertAsync(It.IsAny<Feedback>()))
                 .ReturnsAsync((Feedback f) => f);

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.CustomerName.Should().Be("Thomas");
        result.Rating.Should().Be(5);
        result.Category.Should().Be("Food Quality");
        _repoMock.Verify(r => r.UpsertAsync(It.Is<Feedback>(f =>
            f.CustomerName == "Thomas" &&
            f.Email == "thomas@example.com" &&
            f.Rating == 5
        )), Times.Once);
    }

    [Theory]
    [InlineData("anna@example.com", "a***@example.com")]
    [InlineData("john.doe@gmail.com", "j***@gmail.com")]
    [InlineData("ab@test.org", "a*@test.org")]
    [InlineData("a@b.com", "a@b.com")]
    [InlineData("", "")]
    public void MaskEmail_ReturnsCorrectlyMaskedEmail(string input, string expected)
    {
        // Act
        var result = FeedbackService.MaskEmail(input);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOrderedBySubmittedAtDescending()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var feedbacks = new List<Feedback>
        {
            new() { Id = "f1", CustomerName = "A", Email = "a@a.com", Rating = 4,
                    Category = "General", Message = "Good!", SubmittedAt = now.AddDays(-3) },
            new() { Id = "f2", CustomerName = "B", Email = "b@b.com", Rating = 5,
                    Category = "Service", Message = "Great!", SubmittedAt = now.AddDays(-1) },
            new() { Id = "f3", CustomerName = "C", Email = "c@c.com", Rating = 3,
                    Category = "Ambiance", Message = "OK", SubmittedAt = now.AddDays(-2) }
        };
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<string>())).ReturnsAsync(feedbacks);

        // Act
        var result = (await _sut.GetAllAsync()).ToList();

        // Assert — most recent first
        result[0].CustomerName.Should().Be("B");
        result[2].CustomerName.Should().Be("A");
    }
}

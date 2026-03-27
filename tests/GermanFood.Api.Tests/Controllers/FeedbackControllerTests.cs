using FluentAssertions;
using GermanFood.Api.Controllers;
using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Enums;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace GermanFood.Api.Tests.Controllers;

/// <summary>
/// Unit tests for <see cref="FeedbackController"/>.
/// Verifies GET all, POST submit, and validation failure handling.
/// </summary>
public class FeedbackControllerTests
{
    private readonly Mock<IFeedbackService> _serviceMock = new();
    private readonly FeedbackController _sut;

    public FeedbackControllerTests()
    {
        _sut = new FeedbackController(_serviceMock.Object);
    }

    [Fact]
    public async Task GetAll_Returns200_WithFeedbackList()
    {
        // Arrange
        var feedbacks = new List<FeedbackDto>
        {
            new() { Id = "f1", CustomerName = "Anna", Rating = 5, Category = "Service" },
            new() { Id = "f2", CustomerName = "Bob", Rating = 4, Category = "Food Quality" }
        };
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(feedbacks);

        // Act
        var result = await _sut.GetAll();

        // Assert
        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var list = ok.Value.Should().BeAssignableTo<IEnumerable<FeedbackDto>>().Subject;
        list.Should().HaveCount(2);
    }

    [Fact]
    public async Task Create_Returns201_WithCreatedFeedback()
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
        var created = new FeedbackDto { Id = "f-new", CustomerName = "Thomas", Rating = 5 };
        _serviceMock.Setup(s => s.CreateAsync(request)).ReturnsAsync(created);

        // Act
        var result = await _sut.Create(request);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.StatusCode.Should().Be(201);
    }

    [Fact]
    public async Task Create_Returns400_WhenModelStateIsInvalid()
    {
        // Arrange — simulate model validation failure
        _sut.ModelState.AddModelError("Rating", "Rating must be between 1 and 5.");
        var request = new CreateFeedbackRequest { CustomerName = "Test" };

        // Act
        var result = await _sut.Create(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>()
              .Which.StatusCode.Should().Be(400);
    }

    [Fact]
    public async Task Create_CallsServiceOnce_WhenModelStateIsValid()
    {
        // Arrange
        var request = new CreateFeedbackRequest
        {
            CustomerName = "Anna",
            Email = "anna@test.com",
            Rating = 4,
            Category = "Service",
            Message = "Great service, loved the food!"
        };
        _serviceMock.Setup(s => s.CreateAsync(It.IsAny<CreateFeedbackRequest>()))
                    .ReturnsAsync(new FeedbackDto());

        // Act
        await _sut.Create(request);

        // Assert
        _serviceMock.Verify(s => s.CreateAsync(It.IsAny<CreateFeedbackRequest>()), Times.Once);
    }
}

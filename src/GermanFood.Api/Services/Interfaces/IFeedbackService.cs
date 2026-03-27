using GermanFood.Shared.DTOs;

namespace GermanFood.Api.Services.Interfaces;

/// <summary>
/// Defines business logic operations for managing customer feedback submissions.
/// </summary>
public interface IFeedbackService
{
    /// <summary>
    /// Retrieves all published feedback entries ordered by submission date descending.
    /// </summary>
    /// <returns>A collection of feedback DTOs with masked email addresses.</returns>
    Task<IEnumerable<FeedbackDto>> GetAllAsync();

    /// <summary>
    /// Saves a new customer feedback submission to Cosmos DB.
    /// </summary>
    /// <param name="request">The validated feedback creation request.</param>
    /// <returns>The created feedback entry as a <see cref="FeedbackDto"/>.</returns>
    Task<FeedbackDto> CreateAsync(CreateFeedbackRequest request);
}

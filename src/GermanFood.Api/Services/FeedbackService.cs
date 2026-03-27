using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Models;

namespace GermanFood.Api.Services;

/// <summary>
/// Business logic service for customer feedback operations.
/// Handles creation, retrieval, and email masking of feedback entries.
/// </summary>
public class FeedbackService : IFeedbackService
{
    private readonly ICosmosRepository<Feedback> _repository;

    /// <summary>
    /// Initializes the service with its Cosmos DB repository dependency.
    /// </summary>
    /// <param name="repository">The Cosmos DB repository for Feedback documents.</param>
    public FeedbackService(ICosmosRepository<Feedback> repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<FeedbackDto>> GetAllAsync()
    {
        var query = "SELECT * FROM c WHERE c.type = 'feedback' AND c.isPublished = true ORDER BY c.submittedAt DESC";
        var feedbacks = await _repository.GetAllAsync(query);
        return feedbacks.OrderByDescending(f => f.SubmittedAt).Select(MapToDto);
    }

    /// <inheritdoc/>
    public async Task<FeedbackDto> CreateAsync(CreateFeedbackRequest request)
    {
        var feedback = new Feedback
        {
            CustomerName = request.CustomerName,
            Email = request.Email,
            Rating = request.Rating,
            Category = request.Category,
            Message = request.Message,
            SubmittedAt = DateTime.UtcNow,
            IsPublished = true
        };

        var saved = await _repository.UpsertAsync(feedback);
        return MapToDto(saved);
    }

    /// <summary>
    /// Maps a <see cref="Feedback"/> document to a <see cref="FeedbackDto"/>,
    /// masking the email address for public display.
    /// </summary>
    /// <param name="feedback">The source Feedback document.</param>
    /// <returns>A populated <see cref="FeedbackDto"/> with masked email.</returns>
    private static FeedbackDto MapToDto(Feedback feedback) => new()
    {
        Id = feedback.Id,
        CustomerName = feedback.CustomerName,
        MaskedEmail = MaskEmail(feedback.Email),
        Rating = feedback.Rating,
        Category = feedback.Category,
        Message = feedback.Message,
        SubmittedAt = feedback.SubmittedAt
    };

    /// <summary>
    /// Masks an email address for privacy in public display.
    /// For example: "john.doe@gmail.com" becomes "j***@gmail.com".
    /// </summary>
    /// <param name="email">The full email address to mask.</param>
    /// <returns>The masked email string.</returns>
    public static string MaskEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return string.Empty;

        var atIndex = email.IndexOf('@');
        if (atIndex <= 0) return email;

        var localPart = email[..atIndex];
        var domainPart = email[atIndex..];
        var masked = localPart.Length <= 1
            ? localPart
            : localPart[0] + new string('*', Math.Min(localPart.Length - 1, 3));

        return masked + domainPart;
    }
}

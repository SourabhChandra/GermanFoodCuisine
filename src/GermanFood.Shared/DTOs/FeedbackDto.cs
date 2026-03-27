using System.ComponentModel.DataAnnotations;

namespace GermanFood.Shared.DTOs;

/// <summary>
/// Data Transfer Object for a Feedback entry returned by the API.
/// Email is masked on display for privacy.
/// </summary>
public class FeedbackDto
{
    /// <summary>Unique identifier of the feedback entry.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Full name of the customer who submitted feedback.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Partially masked email for public display (e.g., "j***@gmail.com").
    /// </summary>
    public string MaskedEmail { get; set; } = string.Empty;

    /// <summary>Star rating from 1 (poor) to 5 (excellent).</summary>
    public int Rating { get; set; }

    /// <summary>Category of feedback (e.g., "Food Quality", "Service").</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>The body of the feedback message.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>UTC timestamp when the feedback was submitted.</summary>
    public DateTime SubmittedAt { get; set; }
}

/// <summary>
/// Request model for submitting new customer feedback via the API.
/// Validated using DataAnnotations on both client and server.
/// </summary>
public class CreateFeedbackRequest
{
    /// <summary>Full name of the customer.</summary>
    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Email address of the customer.</summary>
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Star rating from 1 to 5.</summary>
    [Range(1, 5, ErrorMessage = "Please provide a rating between 1 and 5.")]
    public int Rating { get; set; }

    /// <summary>Feedback category selection.</summary>
    [Required(ErrorMessage = "Please select a category.")]
    public string Category { get; set; } = string.Empty;

    /// <summary>Feedback message body.</summary>
    [Required(ErrorMessage = "Please enter your feedback message.")]
    [MinLength(10, ErrorMessage = "Message must be at least 10 characters.")]
    [MaxLength(1000, ErrorMessage = "Message cannot exceed 1000 characters.")]
    public string Message { get; set; } = string.Empty;
}

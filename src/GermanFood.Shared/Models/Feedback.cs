using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace GermanFood.Shared.Models;

/// <summary>
/// Represents a customer feedback submission stored in Cosmos DB.
/// All feedback entries share partition key "feedback" for simplicity.
/// </summary>
public class Feedback
{
    /// <summary>
    /// Unique identifier for the feedback entry (Cosmos DB 'id' field).
    /// Auto-generated as a new GUID string if not provided.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Cosmos DB type discriminator. Always "feedback" for this entity.
    /// </summary>
    [JsonProperty("type")]
    public string Type { get; set; } = "feedback";

    /// <summary>
    /// Partition key for all feedback documents. Set to "feedback".
    /// </summary>
    [JsonProperty("partitionKey")]
    public string PartitionKey { get; set; } = "feedback";

    /// <summary>
    /// Full name of the customer submitting feedback.
    /// </summary>
    [JsonProperty("customerName")]
    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the customer. Partially masked when displayed publicly.
    /// </summary>
    [JsonProperty("email")]
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address format.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Star rating given by the customer, between 1 (poor) and 5 (excellent).
    /// </summary>
    [JsonProperty("rating")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }

    /// <summary>
    /// Category of the feedback (e.g., "Food Quality", "Service", "Ambiance").
    /// </summary>
    [JsonProperty("category")]
    [Required(ErrorMessage = "Category is required.")]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// The main body of the feedback message from the customer.
    /// </summary>
    [JsonProperty("message")]
    [Required(ErrorMessage = "Message is required.")]
    [MinLength(10, ErrorMessage = "Message must be at least 10 characters.")]
    [MaxLength(1000, ErrorMessage = "Message cannot exceed 1000 characters.")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp when the feedback was submitted.
    /// Auto-populated on creation.
    /// </summary>
    [JsonProperty("submittedAt")]
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Indicates whether this feedback is approved for public display.
    /// New submissions default to true (auto-approved for this demo).
    /// </summary>
    [JsonProperty("isPublished")]
    public bool IsPublished { get; set; } = true;
}

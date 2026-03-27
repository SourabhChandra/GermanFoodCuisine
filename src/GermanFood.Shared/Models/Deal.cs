using Newtonsoft.Json;

namespace GermanFood.Shared.Models;

/// <summary>
/// Represents an active promotional deal or offer on the landing page.
/// Stored in Azure Cosmos DB with type discriminator "deal".
/// </summary>
public class Deal
{
    /// <summary>
    /// Unique identifier for the deal (Cosmos DB 'id' field).
    /// Auto-generated as a new GUID string if not provided.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Cosmos DB type discriminator used in single-container design.
    /// Always set to "deal" for this entity.
    /// </summary>
    [JsonProperty("type")]
    public string Type { get; set; } = "deal";

    /// <summary>
    /// Partition key value used for Cosmos DB partitioning.
    /// Set to "deal" for all deal documents.
    /// </summary>
    [JsonProperty("partitionKey")]
    public string PartitionKey { get; set; } = "deal";

    /// <summary>
    /// Display title of the deal (e.g., "Oktoberfest Special Combo").
    /// </summary>
    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Short marketing description of the offer.
    /// </summary>
    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Discount text displayed on the card (e.g., "20% OFF" or "€5 OFF").
    /// </summary>
    [JsonProperty("discount")]
    public string Discount { get; set; } = string.Empty;

    /// <summary>
    /// Numeric discount percentage for calculation purposes (e.g., 20 for 20%).
    /// </summary>
    [JsonProperty("discountPercent")]
    public int DiscountPercent { get; set; }

    /// <summary>
    /// UTC date and time when this deal becomes valid.
    /// </summary>
    [JsonProperty("validFrom")]
    public DateTime ValidFrom { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// UTC date and time when this deal expires and is no longer shown.
    /// </summary>
    [JsonProperty("validUntil")]
    public DateTime ValidUntil { get; set; } = DateTime.UtcNow.AddDays(7);

    /// <summary>
    /// Label for the call-to-action button displayed on the deal card.
    /// Defaults to "Order Now".
    /// </summary>
    [JsonProperty("ctaLabel")]
    public string CtaLabel { get; set; } = "Order Now";

    /// <summary>
    /// Navigation URL for the CTA button (e.g., "/menu").
    /// </summary>
    [JsonProperty("ctaUrl")]
    public string CtaUrl { get; set; } = "/menu";

    /// <summary>
    /// URL to the deal's promotional banner image.
    /// </summary>
    [JsonProperty("imageUrl")]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether the deal is currently active and should be displayed.
    /// </summary>
    [JsonProperty("isActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Optional badge label (e.g., "HOT", "NEW", "LIMITED").
    /// </summary>
    [JsonProperty("badge")]
    public string? Badge { get; set; }
}

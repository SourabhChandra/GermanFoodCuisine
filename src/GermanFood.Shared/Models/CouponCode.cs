using GermanFood.Shared.Enums;
using Newtonsoft.Json;

namespace GermanFood.Shared.Models;

/// <summary>
/// Represents a promotional coupon code that users can enter at checkout for a discount.
/// Stored in Azure Cosmos DB with type discriminator "coupon".
/// Each coupon is linked to a Deal card and displayed on it.
/// </summary>
public class CouponCode
{
    /// <summary>
    /// Unique document identifier (Cosmos DB 'id' field).
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Cosmos DB type discriminator. Always "coupon" for this entity.
    /// </summary>
    [JsonProperty("type")]
    public string Type { get; set; } = "coupon";

    /// <summary>
    /// Partition key value. Always "coupon" for all coupon documents.
    /// </summary>
    [JsonProperty("partitionKey")]
    public string PartitionKey { get; set; } = "coupon";

    /// <summary>
    /// The unique human-readable coupon code that the user types at checkout
    /// (e.g., "OKTOBERFEST25", "SOUP10").
    /// </summary>
    [JsonProperty("code")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Short display name or title for the coupon (e.g., "Oktoberfest Special").
    /// </summary>
    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable description shown on the deal card
    /// (e.g., "Get 25% off your entire order!").
    /// </summary>
    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Discount percentage to apply (e.g., 20 means 20% off the qualifying subtotal).
    /// Must be between 1 and 100.
    /// </summary>
    [JsonProperty("discountPercent")]
    public int DiscountPercent { get; set; }

    /// <summary>
    /// The dish category this coupon applies to.
    /// Use <see cref="CouponCategory.All"/> to apply to every item in the cart.
    /// </summary>
    [JsonProperty("allowedCategory")]
    public CouponCategory AllowedCategory { get; set; } = CouponCategory.All;

    /// <summary>
    /// UTC date/time when this coupon becomes valid and usable.
    /// </summary>
    [JsonProperty("validFrom")]
    public DateTime ValidFrom { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// UTC date/time when this coupon expires and is no longer usable.
    /// </summary>
    [JsonProperty("validUntil")]
    public DateTime ValidUntil { get; set; } = DateTime.UtcNow.AddDays(30);

    /// <summary>
    /// Maximum number of times this coupon can be redeemed across all users.
    /// Set to 0 for unlimited uses.
    /// </summary>
    [JsonProperty("maxUses")]
    public int MaxUses { get; set; } = 0;

    /// <summary>
    /// The ID of the Deal document this coupon is associated with.
    /// Allows the deal card to display its coupon code.
    /// </summary>
    [JsonProperty("dealId")]
    public string? DealId { get; set; }

    /// <summary>
    /// Minimum order subtotal (in EUR) required to apply this coupon.
    /// Set to 0 for no minimum.
    /// </summary>
    [JsonProperty("minimumOrderAmount")]
    public decimal MinimumOrderAmount { get; set; } = 0;

    /// <summary>
    /// Indicates whether this coupon is currently active.
    /// </summary>
    [JsonProperty("isActive")]
    public bool IsActive { get; set; } = true;
}

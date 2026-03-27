namespace GermanFood.Shared.DTOs;

/// <summary>
/// Data Transfer Object for a Deal/Offer returned by the API.
/// Used to decouple the API contract from the Cosmos DB document shape.
/// </summary>
public class DealDto
{
    /// <summary>Unique identifier of the deal.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Display title of the deal (e.g., "Oktoberfest Special Combo").</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Short marketing description of the offer.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Human-readable discount text (e.g., "20% OFF").</summary>
    public string Discount { get; set; } = string.Empty;

    /// <summary>Numeric discount percentage value (e.g., 20).</summary>
    public int DiscountPercent { get; set; }

    /// <summary>UTC date/time when the deal becomes valid.</summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>UTC date/time when the deal expires.</summary>
    public DateTime ValidUntil { get; set; }

    /// <summary>Label for the CTA button (e.g., "Order Now").</summary>
    public string CtaLabel { get; set; } = "Order Now";

    /// <summary>Navigation URL for the CTA button.</summary>
    public string CtaUrl { get; set; } = "/menu";

    /// <summary>URL to the promotional banner image.</summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Indicates whether this deal is active.</summary>
    public bool IsActive { get; set; }

    /// <summary>Optional badge text (e.g., "HOT", "NEW", "LIMITED").</summary>
    public string? Badge { get; set; }
}

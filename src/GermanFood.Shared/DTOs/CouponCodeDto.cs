using GermanFood.Shared.Enums;

namespace GermanFood.Shared.DTOs;

/// <summary>
/// Data Transfer Object for a CouponCode returned by the API.
/// Returned when validating a code at checkout or listing coupons for a deal card.
/// </summary>
public class CouponCodeDto
{
    /// <summary>Unique document identifier.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>The unique coupon code string (e.g., "OKTOBERFEST25").</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Display title of the coupon (e.g., "Oktoberfest Special").</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Human-readable description of the coupon offer.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Discount percentage (e.g., 20 for 20% off).</summary>
    public int DiscountPercent { get; set; }

    /// <summary>The category this coupon applies to.</summary>
    public CouponCategory AllowedCategory { get; set; }

    /// <summary>UTC date/time when the coupon becomes valid.</summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>UTC date/time when the coupon expires.</summary>
    public DateTime ValidUntil { get; set; }

    /// <summary>Minimum order amount required to use this coupon (0 = no minimum).</summary>
    public decimal MinimumOrderAmount { get; set; }

    /// <summary>The Deal ID this coupon is linked to (for display on the deal card).</summary>
    public string? DealId { get; set; }

    /// <summary>Whether the coupon is currently active.</summary>
    public bool IsActive { get; set; }
}

/// <summary>
/// Response returned by the coupon validation endpoint.
/// </summary>
public class CouponValidationResult
{
    /// <summary>Whether the coupon code is valid and applicable to the current cart.</summary>
    public bool IsValid { get; set; }

    /// <summary>Human-readable message explaining the validation result.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>The validated coupon details (null if invalid).</summary>
    public CouponCodeDto? Coupon { get; set; }

    /// <summary>
    /// The calculated discount amount in EUR based on the cart items
    /// that qualify for this coupon's category.
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// The final total after applying the discount.
    /// </summary>
    public decimal FinalTotal { get; set; }
}

/// <summary>
/// Request body for validating a coupon code at checkout.
/// </summary>
public class CouponValidationRequest
{
    /// <summary>The coupon code entered by the user.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>The current cart subtotal before any discount.</summary>
    public decimal CartTotal { get; set; }

    /// <summary>
    /// Per-category subtotals so the API can compute category-restricted discounts.
    /// Key = category name (e.g., "Soups", "MainCourse", "Sweet", "Drinks").
    /// Value = subtotal for that category.
    /// </summary>
    public Dictionary<string, decimal> CategoryTotals { get; set; } = new();
}

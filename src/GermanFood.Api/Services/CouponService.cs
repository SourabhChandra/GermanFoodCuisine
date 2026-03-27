using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Enums;
using GermanFood.Shared.Models;

namespace GermanFood.Api.Services;

/// <summary>
/// Business logic service for coupon code operations.
/// Handles fetching, mapping, and validating coupon documents from Cosmos DB.
/// </summary>
public class CouponService : ICouponService
{
    private readonly ICosmosRepository<CouponCode> _repository;

    /// <summary>Initializes the service with its Cosmos DB repository dependency.</summary>
    public CouponService(ICosmosRepository<CouponCode> repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<CouponCodeDto>> GetActiveCouponsAsync()
    {
        var now = DateTime.UtcNow;
        var query = "SELECT * FROM c WHERE c.type = 'coupon' AND c.isActive = true AND c.validFrom <= @now AND c.validUntil >= @now";
        var coupons = await _repository.QueryAsync(query, new Dictionary<string, object>
        {
            { "@now", now }
        });
        return coupons.Select(MapToDto);
    }

    /// <inheritdoc/>
    public async Task<CouponCodeDto?> GetByDealIdAsync(string dealId)
    {
        var now = DateTime.UtcNow;
        var query = "SELECT * FROM c WHERE c.type = 'coupon' AND c.dealId = @dealId AND c.isActive = true AND c.validFrom <= @now AND c.validUntil >= @now";
        var results = await _repository.QueryAsync(query, new Dictionary<string, object>
        {
            { "@dealId", dealId },
            { "@now", now }
        });
        var coupon = results.FirstOrDefault();
        return coupon is null ? null : MapToDto(coupon);
    }

    /// <inheritdoc/>
    public async Task<CouponCodeDto?> GetByIdAsync(string id)
    {
        var coupon = await _repository.GetByIdAsync(id, "coupon");
        return coupon is null ? null : MapToDto(coupon);
    }

    /// <inheritdoc/>
    public async Task<CouponValidationResult> ValidateCouponAsync(CouponValidationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
            return Fail("Please enter a coupon code.");

        var now = DateTime.UtcNow;
        var normalizedCode = request.Code.Trim().ToUpperInvariant();

        // Look up by code (case-insensitive via UPPER in Cosmos SQL)
        var query = "SELECT * FROM c WHERE c.type = 'coupon' AND UPPER(c.code) = @code";
        var results = await _repository.QueryAsync(query, new Dictionary<string, object>
        {
            { "@code", normalizedCode }
        });

        var coupon = results.FirstOrDefault();

        if (coupon is null)
            return Fail("Coupon code not found.");

        if (!coupon.IsActive)
            return Fail("This coupon is no longer active.");

        if (now < coupon.ValidFrom)
            return Fail($"This coupon is not valid yet. It becomes active on {coupon.ValidFrom:dd MMM yyyy}.");

        if (now > coupon.ValidUntil)
            return Fail("This coupon has expired.");

        if (coupon.MinimumOrderAmount > 0 && request.CartTotal < coupon.MinimumOrderAmount)
            return Fail($"A minimum order of €{coupon.MinimumOrderAmount:F2} is required to use this coupon.");

        // Calculate qualifying subtotal based on allowed category
        decimal qualifyingSubtotal = coupon.AllowedCategory == CouponCategory.All
            ? request.CartTotal
            : request.CategoryTotals.TryGetValue(coupon.AllowedCategory.ToString(), out var catTotal)
                ? catTotal
                : 0m;

        if (qualifyingSubtotal <= 0)
        {
            var categoryLabel = coupon.AllowedCategory == CouponCategory.MainCourse
                ? "Main Course" : coupon.AllowedCategory.ToString();
            return Fail($"This coupon only applies to {categoryLabel} items. Add some to your cart first.");
        }

        var discountAmount = Math.Round(qualifyingSubtotal * coupon.DiscountPercent / 100m, 2);
        var finalTotal = Math.Max(0, request.CartTotal - discountAmount);

        return new CouponValidationResult
        {
            IsValid        = true,
            Message        = $"Coupon applied! You save €{discountAmount:F2} ({coupon.DiscountPercent}% off{(coupon.AllowedCategory != CouponCategory.All ? $" {coupon.AllowedCategory}" : string.Empty)} items).",
            Coupon         = MapToDto(coupon),
            DiscountAmount = discountAmount,
            FinalTotal     = finalTotal
        };
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static CouponValidationResult Fail(string message) => new()
    {
        IsValid = false,
        Message = message
    };

    private static CouponCodeDto MapToDto(CouponCode c) => new()
    {
        Id                  = c.Id,
        Code                = c.Code,
        Title               = c.Title,
        Description         = c.Description,
        DiscountPercent     = c.DiscountPercent,
        AllowedCategory     = c.AllowedCategory,
        ValidFrom           = c.ValidFrom,
        ValidUntil          = c.ValidUntil,
        MinimumOrderAmount  = c.MinimumOrderAmount,
        DealId              = c.DealId,
        IsActive            = c.IsActive
    };
}

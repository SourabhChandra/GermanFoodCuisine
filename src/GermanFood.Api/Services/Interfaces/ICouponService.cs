using GermanFood.Shared.DTOs;

namespace GermanFood.Api.Services.Interfaces;

/// <summary>
/// Defines business logic operations for managing and validating coupon codes.
/// </summary>
public interface ICouponService
{
    /// <summary>
    /// Retrieves all active coupon codes currently within their validity window.
    /// </summary>
    Task<IEnumerable<CouponCodeDto>> GetActiveCouponsAsync();

    /// <summary>
    /// Retrieves the coupon code associated with a specific deal.
    /// </summary>
    /// <param name="dealId">The deal ID to look up.</param>
    Task<CouponCodeDto?> GetByDealIdAsync(string dealId);

    /// <summary>
    /// Retrieves a single coupon by its unique document ID.
    /// </summary>
    Task<CouponCodeDto?> GetByIdAsync(string id);

    /// <summary>
    /// Validates a coupon code against the current cart and returns the
    /// calculated discount amount and final total.
    /// </summary>
    /// <param name="request">Validation request containing the code and cart totals.</param>
    Task<CouponValidationResult> ValidateCouponAsync(CouponValidationRequest request);
}

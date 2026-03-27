using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GermanFood.Api.Controllers;

/// <summary>
/// API controller for coupon code management and validation.
/// Base route: /api/coupons
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CouponsController : ControllerBase
{
    private readonly ICouponService _couponService;

    /// <summary>Initializes the controller with the coupon service dependency.</summary>
    public CouponsController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    /// <summary>
    /// Returns all currently active coupon codes.
    /// </summary>
    /// <returns>A list of active <see cref="CouponCodeDto"/> objects.</returns>
    /// <response code="200">Returns the list of active coupons.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CouponCodeDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CouponCodeDto>>> GetActiveCoupons()
    {
        var coupons = await _couponService.GetActiveCouponsAsync();
        return Ok(coupons);
    }

    /// <summary>
    /// Returns the coupon associated with a specific deal.
    /// Used by the DealCard to display the coupon code to the user.
    /// </summary>
    /// <param name="dealId">The deal ID to look up.</param>
    /// <response code="200">Returns the coupon for the deal.</response>
    /// <response code="404">No active coupon found for this deal.</response>
    [HttpGet("by-deal/{dealId}")]
    [ProducesResponseType(typeof(CouponCodeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CouponCodeDto>> GetByDealId(string dealId)
    {
        var coupon = await _couponService.GetByDealIdAsync(dealId);
        return coupon is null
            ? NotFound(new { message = $"No active coupon found for deal '{dealId}'." })
            : Ok(coupon);
    }

    /// <summary>
    /// Returns a single coupon by its document ID.
    /// </summary>
    /// <param name="id">The coupon's unique identifier.</param>
    /// <response code="200">Returns the coupon.</response>
    /// <response code="404">Coupon not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CouponCodeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CouponCodeDto>> GetById(string id)
    {
        var coupon = await _couponService.GetByIdAsync(id);
        return coupon is null
            ? NotFound(new { message = $"Coupon with ID '{id}' was not found." })
            : Ok(coupon);
    }

    /// <summary>
    /// Validates a coupon code against the current cart and returns the discount amount.
    /// </summary>
    /// <param name="request">The validation request containing the code and cart totals.</param>
    /// <returns>A <see cref="CouponValidationResult"/> indicating validity and discount details.</returns>
    /// <response code="200">Returns the validation result (check IsValid on the result).</response>
    /// <response code="400">Request body is null or malformed.</response>
    [HttpPost("validate")]
    [ProducesResponseType(typeof(CouponValidationResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CouponValidationResult>> ValidateCoupon(
        [FromBody] CouponValidationRequest request)
    {
        if (request is null)
            return BadRequest(new { message = "Request body is required." });

        var result = await _couponService.ValidateCouponAsync(request);
        return Ok(result);
    }
}

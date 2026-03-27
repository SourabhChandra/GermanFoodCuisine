using GermanFood.Shared.DTOs;
using System.Net.Http.Json;

namespace GermanFood.Client.Services.ApiClients;

/// <summary>
/// HTTP client for consuming the Coupons API endpoints.
/// </summary>
public class CouponApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>Initializes the client with the configured HttpClient.</summary>
    public CouponApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>Fetches all active coupon codes from the API.</summary>
    public async Task<List<CouponCodeDto>> GetActiveCouponsAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<List<CouponCodeDto>>("api/coupons");
        return result ?? new List<CouponCodeDto>();
    }

    /// <summary>
    /// Fetches the coupon linked to a specific deal (for display on the deal card).
    /// Returns null if no coupon is associated with the deal.
    /// </summary>
    public async Task<CouponCodeDto?> GetByDealIdAsync(string dealId)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<CouponCodeDto>($"api/coupons/by-deal/{dealId}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    /// <summary>
    /// Sends the coupon code and cart totals to the API for validation.
    /// Returns a <see cref="CouponValidationResult"/> with discount details.
    /// </summary>
    public async Task<CouponValidationResult?> ValidateCouponAsync(CouponValidationRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/coupons/validate", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CouponValidationResult>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}

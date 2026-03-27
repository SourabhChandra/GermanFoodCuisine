using GermanFood.Shared.DTOs;
using System.Net.Http.Json;

namespace GermanFood.Client.Services.ApiClients;

/// <summary>
/// HTTP client for consuming the Stores API endpoints.
/// Supports text search and geolocation-based proximity search.
/// </summary>
public class StoreApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes the client with the configured <see cref="HttpClient"/> base address.
    /// </summary>
    /// <param name="httpClient">The HttpClient instance injected by DI.</param>
    public StoreApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Searches for stores by city name, pincode, or store name.
    /// Returns all stores if query is null or empty.
    /// </summary>
    /// <param name="query">Optional search text.</param>
    /// <returns>List of matching <see cref="StoreDto"/> objects.</returns>
    public async Task<List<StoreDto>> SearchAsync(string? query = null)
    {
        var url = string.IsNullOrWhiteSpace(query)
            ? "api/stores"
            : $"api/stores?q={Uri.EscapeDataString(query)}";

        var result = await _httpClient.GetFromJsonAsync<List<StoreDto>>(url);
        return result ?? new List<StoreDto>();
    }

    /// <summary>
    /// Fetches stores sorted by proximity to the specified coordinates.
    /// </summary>
    /// <param name="latitude">User's latitude in decimal degrees.</param>
    /// <param name="longitude">User's longitude in decimal degrees.</param>
    /// <returns>List of <see cref="StoreDto"/> sorted by distance, with DistanceKm populated.</returns>
    public async Task<List<StoreDto>> GetNearbyAsync(double latitude, double longitude)
    {
        var url = $"api/stores/nearby?lat={latitude}&lon={longitude}";
        var result = await _httpClient.GetFromJsonAsync<List<StoreDto>>(url);
        return result ?? new List<StoreDto>();
    }
}

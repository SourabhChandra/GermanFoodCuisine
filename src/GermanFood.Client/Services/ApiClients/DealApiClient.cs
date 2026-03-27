using GermanFood.Shared.DTOs;
using System.Net.Http.Json;

namespace GermanFood.Client.Services.ApiClients;

/// <summary>
/// HTTP client for consuming the Deals API endpoints.
/// Wraps <see cref="HttpClient"/> with typed methods and error handling.
/// </summary>
public class DealApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes the client with the configured <see cref="HttpClient"/> base address.
    /// </summary>
    /// <param name="httpClient">The HttpClient instance injected by DI.</param>
    public DealApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Fetches all currently active deals from the API.
    /// </summary>
    /// <returns>List of active <see cref="DealDto"/> objects, or an empty list on error.</returns>
    public async Task<List<DealDto>> GetActiveDealsAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<List<DealDto>>("api/deals");
        return result ?? new List<DealDto>();
    }

    /// <summary>
    /// Fetches a single deal by its unique identifier.
    /// </summary>
    /// <param name="id">The deal's unique identifier.</param>
    /// <returns>The <see cref="DealDto"/>, or null if not found.</returns>
    public async Task<DealDto?> GetByIdAsync(string id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<DealDto>($"api/deals/{id}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}

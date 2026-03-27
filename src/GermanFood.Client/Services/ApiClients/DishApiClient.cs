using GermanFood.Shared.DTOs;
using GermanFood.Shared.Enums;
using System.Net.Http.Json;

namespace GermanFood.Client.Services.ApiClients;

/// <summary>
/// HTTP client for consuming the Dishes API endpoints.
/// Supports optional category filtering and featured dish retrieval.
/// </summary>
public class DishApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes the client with the configured <see cref="HttpClient"/> base address.
    /// </summary>
    /// <param name="httpClient">The HttpClient instance injected by DI.</param>
    public DishApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Fetches all available dishes, optionally filtered by category.
    /// </summary>
    /// <param name="category">
    /// Optional <see cref="DishCategory"/> to filter results.
    /// Pass null to retrieve all categories.
    /// </param>
    /// <returns>List of <see cref="DishDto"/> objects, or empty list on error.</returns>
    public async Task<List<DishDto>> GetAllAsync(DishCategory? category = null)
    {
        var url = category.HasValue
            ? $"api/dishes?category={(int)category.Value}"
            : "api/dishes";

        var result = await _httpClient.GetFromJsonAsync<List<DishDto>>(url);
        return result ?? new List<DishDto>();
    }

    /// <summary>
    /// Fetches all dishes marked as featured for landing page display.
    /// </summary>
    /// <returns>List of featured <see cref="DishDto"/> objects.</returns>
    public async Task<List<DishDto>> GetFeaturedAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<List<DishDto>>("api/dishes/featured");
        return result ?? new List<DishDto>();
    }

    /// <summary>
    /// Fetches a single dish by its unique identifier.
    /// </summary>
    /// <param name="id">The dish's unique identifier.</param>
    /// <returns>The <see cref="DishDto"/>, or null if not found.</returns>
    public async Task<DishDto?> GetByIdAsync(string id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<DishDto>($"api/dishes/{id}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}

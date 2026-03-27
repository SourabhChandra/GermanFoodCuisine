using GermanFood.Shared.DTOs;
using System.Net.Http.Json;

namespace GermanFood.Client.Services.ApiClients;

/// <summary>
/// HTTP client for consuming the Feedback API endpoints.
/// Handles both reading existing feedback and submitting new entries.
/// </summary>
public class FeedbackApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes the client with the configured <see cref="HttpClient"/> base address.
    /// </summary>
    /// <param name="httpClient">The HttpClient instance injected by DI.</param>
    public FeedbackApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Fetches all published feedback entries from the API.
    /// </summary>
    /// <returns>List of <see cref="FeedbackDto"/> objects, most recent first.</returns>
    public async Task<List<FeedbackDto>> GetAllAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<List<FeedbackDto>>("api/feedback");
        return result ?? new List<FeedbackDto>();
    }

    /// <summary>
    /// Submits a new customer feedback entry.
    /// </summary>
    /// <param name="request">The validated feedback form data.</param>
    /// <returns>
    /// The created <see cref="FeedbackDto"/> on success.
    /// Throws <see cref="HttpRequestException"/> if the server returns an error.
    /// </returns>
    /// <exception cref="HttpRequestException">Thrown when the API returns a non-success status code.</exception>
    public async Task<FeedbackDto> SubmitAsync(CreateFeedbackRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/feedback", request);
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<FeedbackDto>();
        return created ?? throw new InvalidOperationException("Empty response received from feedback API.");
    }
}

using GermanFood.Shared.DTOs;

namespace GermanFood.Api.Services.Interfaces;

/// <summary>
/// Defines business logic operations for finding and searching store locations.
/// </summary>
public interface IStoreService
{
    /// <summary>
    /// Retrieves all stores, optionally filtered by city or pincode text.
    /// </summary>
    /// <param name="query">
    /// Optional search text matched against city name or pincode.
    /// Pass null or empty to retrieve all stores.
    /// </param>
    /// <returns>A collection of store DTOs matching the query.</returns>
    Task<IEnumerable<StoreDto>> SearchAsync(string? query = null);

    /// <summary>
    /// Retrieves all stores sorted by distance from the given coordinates.
    /// Uses the Haversine formula for distance calculation.
    /// </summary>
    /// <param name="latitude">User's current latitude in decimal degrees.</param>
    /// <param name="longitude">User's current longitude in decimal degrees.</param>
    /// <returns>All store DTOs with <c>DistanceKm</c> populated, sorted nearest-first.</returns>
    Task<IEnumerable<StoreDto>> GetNearbyAsync(double latitude, double longitude);

    /// <summary>
    /// Retrieves a single store by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the store.</param>
    /// <returns>The matching <see cref="StoreDto"/>, or null if not found.</returns>
    Task<StoreDto?> GetByIdAsync(string id);
}

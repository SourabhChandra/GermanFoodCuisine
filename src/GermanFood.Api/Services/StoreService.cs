using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Models;

namespace GermanFood.Api.Services;

/// <summary>
/// Business logic service for store location operations.
/// Handles text-based search, geolocation proximity sorting, and DTO mapping.
/// </summary>
public class StoreService : IStoreService
{
    private readonly ICosmosRepository<Store> _repository;

    /// <summary>
    /// Initializes the service with its Cosmos DB repository dependency.
    /// </summary>
    /// <param name="repository">The Cosmos DB repository for Store documents.</param>
    public StoreService(ICosmosRepository<Store> repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<StoreDto>> SearchAsync(string? query = null)
    {
        var cosmosQuery = "SELECT * FROM c WHERE c.type = 'store'";
        var stores = await _repository.GetAllAsync(cosmosQuery);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var lowerQuery = query.ToLowerInvariant();
            stores = stores.Where(s =>
                s.City.ToLowerInvariant().Contains(lowerQuery) ||
                s.Pincode.Contains(lowerQuery) ||
                s.Name.ToLowerInvariant().Contains(lowerQuery));
        }

        return stores.OrderBy(s => s.City).Select(MapToDto);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<StoreDto>> GetNearbyAsync(double latitude, double longitude)
    {
        var cosmosQuery = "SELECT * FROM c WHERE c.type = 'store'";
        var stores = await _repository.GetAllAsync(cosmosQuery);

        return stores
            .Select(s =>
            {
                var dto = MapToDto(s);
                dto.DistanceKm = CalculateHaversineDistanceKm(latitude, longitude, s.Latitude, s.Longitude);
                return dto;
            })
            .OrderBy(s => s.DistanceKm);
    }

    /// <inheritdoc/>
    public async Task<StoreDto?> GetByIdAsync(string id)
    {
        // Stores are partitioned by city — cross-partition point read via query
        var query = "SELECT * FROM c WHERE c.type = 'store' AND c.id = @id";
        var results = await _repository.QueryAsync(query, new Dictionary<string, object>
        {
            { "@id", id }
        });
        var store = results.FirstOrDefault();
        return store is null ? null : MapToDto(store);
    }

    /// <summary>
    /// Calculates the great-circle distance between two geographic coordinates
    /// using the Haversine formula.
    /// </summary>
    /// <param name="lat1">Latitude of point 1 in decimal degrees.</param>
    /// <param name="lon1">Longitude of point 1 in decimal degrees.</param>
    /// <param name="lat2">Latitude of point 2 in decimal degrees.</param>
    /// <param name="lon2">Longitude of point 2 in decimal degrees.</param>
    /// <returns>Distance in kilometers between the two points.</returns>
    public static double CalculateHaversineDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadiusKm = 6371.0;
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2))
              * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return Math.Round(earthRadiusKm * c, 2);
    }

    /// <summary>
    /// Converts an angle from degrees to radians.
    /// </summary>
    /// <param name="degrees">Angle in degrees.</param>
    /// <returns>Angle in radians.</returns>
    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;

    /// <summary>
    /// Maps a <see cref="Store"/> Cosmos DB document to a <see cref="StoreDto"/>.
    /// </summary>
    /// <param name="store">The source Store document.</param>
    /// <returns>A populated <see cref="StoreDto"/>.</returns>
    private static StoreDto MapToDto(Store store) => new()
    {
        Id = store.Id,
        Name = store.Name,
        Address = store.Address,
        City = store.City,
        Pincode = store.Pincode,
        Phone = store.Phone,
        Timings = store.Timings,
        Latitude = store.Latitude,
        Longitude = store.Longitude,
        ImageUrl = store.ImageUrl,
        DistanceKm = store.DistanceKm
    };
}

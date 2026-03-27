namespace GermanFood.Shared.DTOs;

/// <summary>
/// Data Transfer Object for a Store location returned by the API.
/// Includes optional computed distance from the user's location.
/// </summary>
public class StoreDto
{
    /// <summary>Unique identifier of the store.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Display name of the store (e.g., "Zum Goldenen Hirsch - Berlin").</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Street address of the store.</summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>City in which the store is located.</summary>
    public string City { get; set; } = string.Empty;

    /// <summary>Postal / pin code of the store.</summary>
    public string Pincode { get; set; } = string.Empty;

    /// <summary>Contact phone number.</summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>Operating hours as a human-readable string.</summary>
    public string Timings { get; set; } = string.Empty;

    /// <summary>Geographic latitude coordinate.</summary>
    public double Latitude { get; set; }

    /// <summary>Geographic longitude coordinate.</summary>
    public double Longitude { get; set; }

    /// <summary>URL to a store photo.</summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Distance from the user's current location in kilometers.
    /// Null when location-based search was not used.
    /// </summary>
    public double? DistanceKm { get; set; }

    /// <summary>
    /// Formatted distance string for display (e.g., "2.4 km" or "850 m").
    /// </summary>
    public string DistanceDisplay => DistanceKm.HasValue
        ? DistanceKm.Value < 1.0
            ? $"{(int)(DistanceKm.Value * 1000)} m"
            : $"{DistanceKm.Value:F1} km"
        : string.Empty;
}

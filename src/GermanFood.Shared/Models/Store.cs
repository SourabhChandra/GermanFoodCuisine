using Newtonsoft.Json;

namespace GermanFood.Shared.Models;

/// <summary>
/// Represents a physical German food dine-in store location.
/// Stored in Azure Cosmos DB partitioned by city for efficient geo-based queries.
/// </summary>
public class Store
{
    /// <summary>
    /// Unique identifier for the store (Cosmos DB 'id' field).
    /// Auto-generated as a new GUID string if not provided.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Cosmos DB type discriminator. Always "store" for this entity.
    /// </summary>
    [JsonProperty("type")]
    public string Type { get; set; } = "store";

    /// <summary>
    /// Partition key — set to the city name for geo-based queries.
    /// </summary>
    [JsonProperty("partitionKey")]
    public string PartitionKey { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the store (e.g., "Zum Goldenen Hirsch - Berlin").
    /// </summary>
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Street address of the store.
    /// </summary>
    [JsonProperty("address")]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// City in which the store is located.
    /// </summary>
    [JsonProperty("city")]
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Postal / pin code of the store.
    /// </summary>
    [JsonProperty("pincode")]
    public string Pincode { get; set; } = string.Empty;

    /// <summary>
    /// Contact phone number for the store.
    /// </summary>
    [JsonProperty("phone")]
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Operating hours as a human-readable string (e.g., "Mon–Fri: 10:00–22:00").
    /// </summary>
    [JsonProperty("timings")]
    public string Timings { get; set; } = string.Empty;

    /// <summary>
    /// Geographic latitude coordinate used for distance calculations.
    /// </summary>
    [JsonProperty("latitude")]
    public double Latitude { get; set; }

    /// <summary>
    /// Geographic longitude coordinate used for distance calculations.
    /// </summary>
    [JsonProperty("longitude")]
    public double Longitude { get; set; }

    /// <summary>
    /// URL to a photo of the store exterior or interior.
    /// </summary>
    [JsonProperty("imageUrl")]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Computed distance in kilometers from the user's location.
    /// Not stored in DB — calculated at query time and populated in the DTO.
    /// </summary>
    [JsonProperty("distanceKm")]
    public double? DistanceKm { get; set; }
}

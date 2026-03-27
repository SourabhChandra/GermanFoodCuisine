using GermanFood.Shared.Enums;
using Newtonsoft.Json;

namespace GermanFood.Shared.Models;

/// <summary>
/// Represents a dish on the German food menu.
/// Stored in Azure Cosmos DB partitioned by category.
/// </summary>
public class Dish
{
    /// <summary>
    /// Unique identifier for the dish (Cosmos DB 'id' field).
    /// Auto-generated as a new GUID string if not provided.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Cosmos DB type discriminator. Always "dish" for this entity.
    /// </summary>
    [JsonProperty("type")]
    public string Type { get; set; } = "dish";

    /// <summary>
    /// Partition key — set to the string value of the dish Category enum.
    /// Enables efficient filtering by category in Cosmos DB.
    /// </summary>
    [JsonProperty("partitionKey")]
    public string PartitionKey { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the dish in English (e.g., "Wiener Schnitzel").
    /// </summary>
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Authentic German name of the dish for cultural display.
    /// </summary>
    [JsonProperty("nameGerman")]
    public string NameGerman { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the dish, including preparation style and flavors.
    /// </summary>
    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Price of the dish in Euros.
    /// </summary>
    [JsonProperty("price")]
    public decimal Price { get; set; }

    /// <summary>
    /// URL to the main dish image displayed in the menu grid.
    /// </summary>
    [JsonProperty("imageUrl")]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Menu category this dish belongs to (Soups, MainCourse, Sweet, Drinks).
    /// </summary>
    [JsonProperty("category")]
    public DishCategory Category { get; set; }

    /// <summary>
    /// List of allergens present in this dish (e.g., ["Gluten", "Dairy", "Eggs"]).
    /// </summary>
    [JsonProperty("allergens")]
    public List<string> Allergens { get; set; } = new();

    /// <summary>
    /// List of ingredients used in this dish.
    /// </summary>
    [JsonProperty("ingredients")]
    public List<string> Ingredients { get; set; } = new();

    /// <summary>
    /// Average customer rating from 0.0 to 5.0.
    /// </summary>
    [JsonProperty("rating")]
    public double Rating { get; set; }

    /// <summary>
    /// Total number of customer ratings contributing to the average rating.
    /// </summary>
    [JsonProperty("reviewCount")]
    public int ReviewCount { get; set; }

    /// <summary>
    /// Indicates whether the dish is currently available to order.
    /// </summary>
    [JsonProperty("isAvailable")]
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// Indicates whether the dish is featured on the landing page.
    /// </summary>
    [JsonProperty("isFeatured")]
    public bool IsFeatured { get; set; }

    /// <summary>
    /// Estimated preparation time in minutes.
    /// </summary>
    [JsonProperty("prepTimeMinutes")]
    public int PrepTimeMinutes { get; set; }

    /// <summary>
    /// Approximate calorie count for the dish.
    /// </summary>
    [JsonProperty("calories")]
    public int Calories { get; set; }
}

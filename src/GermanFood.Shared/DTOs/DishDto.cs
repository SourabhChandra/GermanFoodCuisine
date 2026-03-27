using GermanFood.Shared.Enums;

namespace GermanFood.Shared.DTOs;

/// <summary>
/// Data Transfer Object for a Dish returned by the API.
/// Used to expose dish data to the Blazor client without Cosmos DB-specific fields.
/// </summary>
public class DishDto
{
    /// <summary>Unique identifier of the dish.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>English display name of the dish (e.g., "Wiener Schnitzel").</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Authentic German name of the dish.</summary>
    public string NameGerman { get; set; } = string.Empty;

    /// <summary>Detailed description of the dish.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Price of the dish in Euros.</summary>
    public decimal Price { get; set; }

    /// <summary>URL to the main dish image.</summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Menu category (Soups, MainCourse, Sweet, Drinks).</summary>
    public DishCategory Category { get; set; }

    /// <summary>String representation of the category for display.</summary>
    public string CategoryDisplay => Category switch
    {
        DishCategory.Soups => "Soups",
        DishCategory.MainCourse => "Main Course",
        DishCategory.Sweet => "Sweet",
        DishCategory.Drinks => "Drinks",
        _ => Category.ToString()
    };

    /// <summary>List of allergens present in the dish.</summary>
    public List<string> Allergens { get; set; } = new();

    /// <summary>List of ingredients used in the dish.</summary>
    public List<string> Ingredients { get; set; } = new();

    /// <summary>Average customer rating (0.0 to 5.0).</summary>
    public double Rating { get; set; }

    /// <summary>Total number of customer ratings.</summary>
    public int ReviewCount { get; set; }

    /// <summary>Whether the dish is currently available to order.</summary>
    public bool IsAvailable { get; set; }

    /// <summary>Whether the dish is featured on the landing page.</summary>
    public bool IsFeatured { get; set; }

    /// <summary>Estimated preparation time in minutes.</summary>
    public int PrepTimeMinutes { get; set; }

    /// <summary>Approximate calorie count.</summary>
    public int Calories { get; set; }
}

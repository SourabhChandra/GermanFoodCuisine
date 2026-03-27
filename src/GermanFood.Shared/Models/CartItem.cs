using GermanFood.Shared.Enums;

namespace GermanFood.Shared.Models;

/// <summary>
/// Represents a single item in the shopping cart.
/// Cart data is maintained client-side only (not persisted to Cosmos DB).
/// </summary>
public class CartItem
{
    /// <summary>
    /// Identifier of the dish being added to cart.
    /// References the <see cref="Dish.Id"/> field.
    /// </summary>
    public string DishId { get; set; } = string.Empty;

    /// <summary>
    /// Display name of the dish at the time it was added to cart.
    /// </summary>
    public string DishName { get; set; } = string.Empty;

    /// <summary>
    /// URL to the dish thumbnail image for cart display.
    /// </summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Unit price of the dish in Euros at the time it was added.
    /// Captured at add-time so price changes don't silently affect the cart.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Quantity of this dish in the cart. Must be at least 1.
    /// </summary>
    public int Quantity { get; set; } = 1;

    /// <summary>
    /// Prep time in minutes for this dish, captured at add-time.
    /// Used to calculate estimated delivery time dynamically.
    /// </summary>
    public int PrepTimeMinutes { get; set; }

    /// <summary>
    /// The dish category captured at add-time.
    /// Used to apply category-restricted coupon discounts.
    /// </summary>
    public DishCategory Category { get; set; } = DishCategory.MainCourse;

    /// <summary>
    /// Computed total price for this line item (UnitPrice × Quantity).
    /// </summary>
    public decimal LineTotal => UnitPrice * Quantity;
}


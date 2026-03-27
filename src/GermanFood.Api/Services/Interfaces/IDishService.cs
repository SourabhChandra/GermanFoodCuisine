using GermanFood.Shared.DTOs;
using GermanFood.Shared.Enums;

namespace GermanFood.Api.Services.Interfaces;

/// <summary>
/// Defines business logic operations for managing menu dishes.
/// </summary>
public interface IDishService
{
    /// <summary>
    /// Retrieves all available dishes, optionally filtered by category.
    /// </summary>
    /// <param name="category">
    /// Optional <see cref="DishCategory"/> to filter results.
    /// If null, all available dishes are returned.
    /// </param>
    /// <returns>A collection of dish DTOs matching the filter.</returns>
    Task<IEnumerable<DishDto>> GetAllAsync(DishCategory? category = null);

    /// <summary>
    /// Retrieves all dishes marked as featured for display on the landing page.
    /// </summary>
    /// <returns>A collection of featured dish DTOs.</returns>
    Task<IEnumerable<DishDto>> GetFeaturedAsync();

    /// <summary>
    /// Retrieves a single dish by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the dish.</param>
    /// <returns>The matching <see cref="DishDto"/>, or null if not found.</returns>
    Task<DishDto?> GetByIdAsync(string id);
}

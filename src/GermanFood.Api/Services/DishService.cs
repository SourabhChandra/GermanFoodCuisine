using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Enums;
using GermanFood.Shared.Models;

namespace GermanFood.Api.Services;

/// <summary>
/// Business logic service for dish menu operations.
/// Handles category filtering, featured dish retrieval, and DTO mapping.
/// </summary>
public class DishService : IDishService
{
    private readonly ICosmosRepository<Dish> _repository;

    /// <summary>
    /// Initializes the service with its Cosmos DB repository dependency.
    /// </summary>
    /// <param name="repository">The Cosmos DB repository for Dish documents.</param>
    public DishService(ICosmosRepository<Dish> repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<DishDto>> GetAllAsync(DishCategory? category = null)
    {
        IEnumerable<Dish> dishes;

        if (category.HasValue)
        {
            // Filter by category using parameterized query against partitionKey
            var query = "SELECT * FROM c WHERE c.type = 'dish' AND c.isAvailable = true AND c.category = @category";
            dishes = await _repository.QueryAsync(query, new Dictionary<string, object>
            {
                { "@category", (int)category.Value }
            });
        }
        else
        {
            // Retrieve all available dishes
            var query = "SELECT * FROM c WHERE c.type = 'dish' AND c.isAvailable = true";
            dishes = await _repository.GetAllAsync(query);
        }

        return dishes.OrderBy(d => d.Category).ThenBy(d => d.Name).Select(MapToDto);
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<DishDto>> GetFeaturedAsync()
    {
        var query = "SELECT * FROM c WHERE c.type = 'dish' AND c.isAvailable = true AND c.isFeatured = true";
        var dishes = await _repository.GetAllAsync(query);
        return dishes.Select(MapToDto);
    }

    /// <inheritdoc/>
    public async Task<DishDto?> GetByIdAsync(string id)
    {
        // Try all categories since we don't know the partition key from just the id
        foreach (DishCategory cat in Enum.GetValues<DishCategory>())
        {
            var dish = await _repository.GetByIdAsync(id, cat.ToString());
            if (dish is not null) return MapToDto(dish);
        }
        return null;
    }

    /// <summary>
    /// Maps a <see cref="Dish"/> Cosmos DB document to a <see cref="DishDto"/> for the API response.
    /// </summary>
    /// <param name="dish">The source Dish document.</param>
    /// <returns>A populated <see cref="DishDto"/>.</returns>
    private static DishDto MapToDto(Dish dish) => new()
    {
        Id = dish.Id,
        Name = dish.Name,
        NameGerman = dish.NameGerman,
        Description = dish.Description,
        Price = dish.Price,
        ImageUrl = dish.ImageUrl,
        Category = dish.Category,
        Allergens = dish.Allergens,
        Ingredients = dish.Ingredients,
        Rating = dish.Rating,
        ReviewCount = dish.ReviewCount,
        IsAvailable = dish.IsAvailable,
        IsFeatured = dish.IsFeatured,
        PrepTimeMinutes = dish.PrepTimeMinutes,
        Calories = dish.Calories
    };
}

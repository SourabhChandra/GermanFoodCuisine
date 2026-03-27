using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GermanFood.Api.Controllers;

/// <summary>
/// API controller for retrieving menu dishes grouped by category.
/// Base route: /api/dishes
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DishesController : ControllerBase
{
    private readonly IDishService _dishService;

    /// <summary>
    /// Initializes the controller with the dish service dependency.
    /// </summary>
    /// <param name="dishService">Business logic service for dish operations.</param>
    public DishesController(IDishService dishService)
    {
        _dishService = dishService;
    }

    /// <summary>
    /// Returns all available dishes, optionally filtered by category.
    /// </summary>
    /// <param name="category">
    /// Optional category filter: Soups=0, MainCourse=1, Sweet=2, Drinks=3.
    /// Omit to retrieve all categories.
    /// </param>
    /// <returns>A list of <see cref="DishDto"/> objects.</returns>
    /// <response code="200">Returns the list of dishes.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DishDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DishDto>>> GetAll([FromQuery] DishCategory? category = null)
    {
        var dishes = await _dishService.GetAllAsync(category);
        return Ok(dishes);
    }

    /// <summary>
    /// Returns all dishes marked as featured for landing page display.
    /// </summary>
    /// <returns>A list of featured <see cref="DishDto"/> objects.</returns>
    /// <response code="200">Returns the featured dishes.</response>
    [HttpGet("featured")]
    [ProducesResponseType(typeof(IEnumerable<DishDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DishDto>>> GetFeatured()
    {
        var dishes = await _dishService.GetFeaturedAsync();
        return Ok(dishes);
    }

    /// <summary>
    /// Returns a single dish by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the dish.</param>
    /// <returns>The matching <see cref="DishDto"/>.</returns>
    /// <response code="200">Returns the dish.</response>
    /// <response code="404">Dish with the specified ID was not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DishDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DishDto>> GetById(string id)
    {
        var dish = await _dishService.GetByIdAsync(id);
        return dish is null ? NotFound(new { message = $"Dish with ID '{id}' was not found." }) : Ok(dish);
    }
}

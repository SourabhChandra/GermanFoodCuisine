using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GermanFood.Api.Controllers;

/// <summary>
/// API controller for finding and searching dine-in store locations.
/// Supports text search (city/pincode) and geolocation-based proximity search.
/// Base route: /api/stores
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StoresController : ControllerBase
{
    private readonly IStoreService _storeService;

    /// <summary>
    /// Initializes the controller with the store service dependency.
    /// </summary>
    /// <param name="storeService">Business logic service for store operations.</param>
    public StoresController(IStoreService storeService)
    {
        _storeService = storeService;
    }

    /// <summary>
    /// Searches for stores by city name, pincode, or store name.
    /// Returns all stores if no query is provided.
    /// </summary>
    /// <param name="q">Optional search text to filter stores by city, pincode, or name.</param>
    /// <returns>A list of matching <see cref="StoreDto"/> objects.</returns>
    /// <response code="200">Returns the list of matching stores.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<StoreDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<StoreDto>>> Search([FromQuery] string? q = null)
    {
        var stores = await _storeService.SearchAsync(q);
        return Ok(stores);
    }

    /// <summary>
    /// Returns all stores sorted by distance from the provided coordinates.
    /// Each store in the response will have the DistanceKm field populated.
    /// </summary>
    /// <param name="lat">User's current latitude in decimal degrees.</param>
    /// <param name="lon">User's current longitude in decimal degrees.</param>
    /// <returns>All stores with distance populated, sorted nearest-first.</returns>
    /// <response code="200">Returns the stores sorted by proximity.</response>
    /// <response code="400">Latitude or longitude values are out of valid range.</response>
    [HttpGet("nearby")]
    [ProducesResponseType(typeof(IEnumerable<StoreDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<StoreDto>>> GetNearby(
        [FromQuery] double lat,
        [FromQuery] double lon)
    {
        if (lat < -90 || lat > 90 || lon < -180 || lon > 180)
            return BadRequest(new { message = "Invalid latitude or longitude values." });

        var stores = await _storeService.GetNearbyAsync(lat, lon);
        return Ok(stores);
    }

    /// <summary>
    /// Returns a single store by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the store.</param>
    /// <returns>The matching <see cref="StoreDto"/>.</returns>
    /// <response code="200">Returns the store.</response>
    /// <response code="404">Store with the specified ID was not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(StoreDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StoreDto>> GetById(string id)
    {
        var store = await _storeService.GetByIdAsync(id);
        return store is null ? NotFound(new { message = $"Store with ID '{id}' was not found." }) : Ok(store);
    }
}

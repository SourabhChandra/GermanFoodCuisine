using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace GermanFood.Api.Controllers;

/// <summary>
/// API controller for managing promotional deals and offers displayed on the landing page.
/// Base route: /api/deals
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DealsController : ControllerBase
{
    private readonly IDealService _dealService;

    /// <summary>
    /// Initializes the controller with the deal service dependency.
    /// </summary>
    /// <param name="dealService">Business logic service for deal operations.</param>
    public DealsController(IDealService dealService)
    {
        _dealService = dealService;
    }

    /// <summary>
    /// Returns all currently active promotional deals.
    /// A deal is active if isActive=true and the current UTC time is within its validity window.
    /// </summary>
    /// <returns>A list of active <see cref="DealDto"/> objects ordered by expiry date.</returns>
    /// <response code="200">Returns the list of active deals.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DealDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DealDto>>> GetActiveDeals()
    {
        var deals = await _dealService.GetActiveDealsAsync();
        return Ok(deals);
    }

    /// <summary>
    /// Returns a single deal by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the deal.</param>
    /// <returns>The matching <see cref="DealDto"/>.</returns>
    /// <response code="200">Returns the deal.</response>
    /// <response code="404">Deal with the specified ID was not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DealDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DealDto>> GetById(string id)
    {
        var deal = await _dealService.GetByIdAsync(id);
        return deal is null ? NotFound(new { message = $"Deal with ID '{id}' was not found." }) : Ok(deal);
    }
}

using GermanFood.Shared.DTOs;

namespace GermanFood.Api.Services.Interfaces;

/// <summary>
/// Defines business logic operations for managing deals and promotional offers.
/// </summary>
public interface IDealService
{
    /// <summary>
    /// Retrieves all active deals currently valid (ValidFrom &lt;= now &lt;= ValidUntil).
    /// </summary>
    /// <returns>A collection of active deal DTOs ordered by ValidUntil ascending.</returns>
    Task<IEnumerable<DealDto>> GetActiveDealsAsync();

    /// <summary>
    /// Retrieves a single deal by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the deal.</param>
    /// <returns>The matching <see cref="DealDto"/>, or null if not found.</returns>
    Task<DealDto?> GetByIdAsync(string id);
}

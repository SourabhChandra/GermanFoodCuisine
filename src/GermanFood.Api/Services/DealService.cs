using GermanFood.Api.Repositories.Interfaces;
using GermanFood.Api.Services.Interfaces;
using GermanFood.Shared.DTOs;
using GermanFood.Shared.Models;

namespace GermanFood.Api.Services;

/// <summary>
/// Business logic service for deal/offer operations.
/// Fetches deal documents from Cosmos DB and maps them to DTOs for the API response.
/// </summary>
public class DealService : IDealService
{
    private readonly ICosmosRepository<Deal> _repository;

    /// <summary>
    /// Initializes the service with its Cosmos DB repository dependency.
    /// </summary>
    /// <param name="repository">The Cosmos DB repository for Deal documents.</param>
    public DealService(ICosmosRepository<Deal> repository)
    {
        _repository = repository;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<DealDto>> GetActiveDealsAsync()
    {
        var now = DateTime.UtcNow;
        var query = "SELECT * FROM c WHERE c.type = 'deal' AND c.isActive = true AND c.validFrom <= @now AND c.validUntil >= @now";
        var deals = await _repository.QueryAsync(query, new Dictionary<string, object>
        {
            { "@now", now }
        });

        return deals
            .OrderBy(d => d.ValidUntil)
            .Select(MapToDto);
    }

    /// <inheritdoc/>
    public async Task<DealDto?> GetByIdAsync(string id)
    {
        var deal = await _repository.GetByIdAsync(id, "deal");
        return deal is null ? null : MapToDto(deal);
    }

    /// <summary>
    /// Maps a <see cref="Deal"/> Cosmos DB document to a <see cref="DealDto"/> for the API response.
    /// </summary>
    /// <param name="deal">The source Deal document.</param>
    /// <returns>A populated <see cref="DealDto"/>.</returns>
    private static DealDto MapToDto(Deal deal) => new()
    {
        Id = deal.Id,
        Title = deal.Title,
        Description = deal.Description,
        Discount = deal.Discount,
        DiscountPercent = deal.DiscountPercent,
        ValidFrom = deal.ValidFrom,
        ValidUntil = deal.ValidUntil,
        CtaLabel = deal.CtaLabel,
        CtaUrl = deal.CtaUrl,
        ImageUrl = deal.ImageUrl,
        IsActive = deal.IsActive,
        Badge = deal.Badge
    };
}

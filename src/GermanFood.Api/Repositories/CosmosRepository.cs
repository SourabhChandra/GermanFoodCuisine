using System.Net;
using GermanFood.Api.Repositories.Interfaces;
using Microsoft.Azure.Cosmos;

namespace GermanFood.Api.Repositories;

/// <summary>
/// Azure Cosmos DB implementation of the generic repository pattern.
/// Uses the official Microsoft.Azure.Cosmos SDK to interact with the emulator or cloud instance.
/// </summary>
/// <typeparam name="T">The entity type stored in Cosmos DB. Must be a reference type.</typeparam>
public class CosmosRepository<T> : ICosmosRepository<T> where T : class
{
    private readonly Container _container;

    /// <summary>
    /// Initializes the repository with the Cosmos DB container resolved from configuration.
    /// </summary>
    /// <param name="client">The singleton <see cref="CosmosClient"/> instance.</param>
    /// <param name="configuration">App configuration for reading DB/container names.</param>
    public CosmosRepository(CosmosClient client, IConfiguration configuration)
    {
        var databaseName = configuration["CosmosDb:DatabaseName"]
            ?? throw new InvalidOperationException("CosmosDb:DatabaseName is not configured.");
        var containerName = configuration["CosmosDb:ContainerName"]
            ?? throw new InvalidOperationException("CosmosDb:ContainerName is not configured.");

        _container = client.GetDatabase(databaseName).GetContainer(containerName);
    }

    /// <inheritdoc/>
    public async Task<T?> GetByIdAsync(string id, string partitionKey)
    {
        try
        {
            var response = await _container.ReadItemAsync<T>(id, new PartitionKey(partitionKey));
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            // Return null for not-found rather than throwing — caller decides behavior
            return null;
        }
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<T>> GetAllAsync(string? queryString = null)
    {
        var query = queryString ?? "SELECT * FROM c";
        return await ExecuteQueryAsync(new QueryDefinition(query));
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<T>> QueryAsync(string query, Dictionary<string, object>? parameters = null)
    {
        var queryDef = new QueryDefinition(query);

        if (parameters is not null)
        {
            foreach (var (key, value) in parameters)
            {
                queryDef = queryDef.WithParameter(key, value);
            }
        }

        return await ExecuteQueryAsync(queryDef);
    }

    /// <inheritdoc/>
    public async Task<T> UpsertAsync(T item)
    {
        var response = await _container.UpsertItemAsync(item);
        return response.Resource;
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(string id, string partitionKey)
    {
        await _container.DeleteItemAsync<T>(id, new PartitionKey(partitionKey));
    }

    /// <summary>
    /// Internal helper that executes a <see cref="QueryDefinition"/> and collects all pages of results.
    /// </summary>
    /// <param name="queryDef">The Cosmos DB query definition to execute.</param>
    /// <returns>All matching documents across all result pages.</returns>
    private async Task<IEnumerable<T>> ExecuteQueryAsync(QueryDefinition queryDef)
    {
        var results = new List<T>();
        using var feed = _container.GetItemQueryIterator<T>(queryDef);

        while (feed.HasMoreResults)
        {
            var batch = await feed.ReadNextAsync();
            results.AddRange(batch);
        }

        return results;
    }
}

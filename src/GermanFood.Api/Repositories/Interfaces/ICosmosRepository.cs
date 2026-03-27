namespace GermanFood.Api.Repositories.Interfaces;

/// <summary>
/// Generic repository interface for Azure Cosmos DB NoSQL operations.
/// Abstracts the Cosmos DB SDK to enable dependency injection and unit testing via mocking.
/// </summary>
/// <typeparam name="T">The entity type stored in Cosmos DB. Must be a reference type.</typeparam>
public interface ICosmosRepository<T> where T : class
{
    /// <summary>
    /// Retrieves a single document by its unique ID and partition key.
    /// </summary>
    /// <param name="id">The document's unique identifier (Cosmos DB 'id' field).</param>
    /// <param name="partitionKey">The partition key value of the document.</param>
    /// <returns>The document if found; otherwise null.</returns>
    Task<T?> GetByIdAsync(string id, string partitionKey);

    /// <summary>
    /// Retrieves all documents matching an optional SQL query string.
    /// If no query is provided, returns all documents of type T.
    /// </summary>
    /// <param name="queryString">
    /// Optional SQL query string (e.g., "SELECT * FROM c WHERE c.type = 'dish'").
    /// </param>
    /// <returns>A collection of matching documents.</returns>
    Task<IEnumerable<T>> GetAllAsync(string? queryString = null);

    /// <summary>
    /// Executes a parameterized SQL query against the Cosmos DB container.
    /// </summary>
    /// <param name="query">The SQL query string with named parameters (e.g., "@category").</param>
    /// <param name="parameters">
    /// Dictionary of parameter name-to-value pairs used in the query.
    /// </param>
    /// <returns>A collection of documents matching the query.</returns>
    Task<IEnumerable<T>> QueryAsync(string query, Dictionary<string, object>? parameters = null);

    /// <summary>
    /// Inserts or updates (upserts) a document in the Cosmos DB container.
    /// </summary>
    /// <param name="item">The document to upsert.</param>
    /// <returns>The upserted document as returned by Cosmos DB.</returns>
    Task<T> UpsertAsync(T item);

    /// <summary>
    /// Deletes a document by its unique ID and partition key.
    /// </summary>
    /// <param name="id">The unique identifier of the document to delete.</param>
    /// <param name="partitionKey">The partition key value of the document to delete.</param>
    Task DeleteAsync(string id, string partitionKey);
}

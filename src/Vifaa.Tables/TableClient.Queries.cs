using Azure;
using Vifaa.Tables.Internal;
using ITableEntity = Vifaa.Tables.Models.ITableEntity;
using AzureTableEntity = Azure.Data.Tables.TableEntity;

namespace Vifaa.Tables;

public partial class TableClient {
    /// <summary>
    /// Queries entities from a table using an optional filter.
    /// <para>
    /// Filters use OData query syntax. For example: "PartitionKey eq 'Sales' and Timestamp gt datetime'2023-01-01T00:00:00Z'".
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/querying-tables-and-entities">Querying Tables and Entities</see>
    /// </para>
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/> and have a parameterless constructor.</typeparam>
    /// <param name="tableName">The name of the table to query.</param>
    /// <param name="filter">Optional OData filter expression to apply to the query.</param>
    /// <param name="maxPerPage">Optional maximum number of entities to return per page.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of entities matching the filter criteria.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<T>> QueryEntitiesAsync<T>(string tableName, string filter = null, int? maxPerPage = null, CancellationToken cancellationToken = default) where T : class, ITableEntity, new() {
        Guard.TableName(tableName, nameof(tableName));

        var results = new List<T>();

        try {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            var queryResults = tableClient.QueryAsync<AzureTableEntity>(filter, maxPerPage, cancellationToken: cancellationToken);

            await foreach (var entity in queryResults) {
                results.Add(TableEntityMapper.FromAzureEntity<T>(entity));
            }

            return results;
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to query entities from table '{tableName}'.");
        }
    }

    /// <summary>
    /// Queries all entities with a specific partition key.
    /// <para>
    /// This is a convenience method that filters by PartitionKey. Querying by partition key
    /// is efficient because entities are stored together by partition.
    /// </para>
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/> and have a parameterless constructor.</typeparam>
    /// <param name="tableName">The name of the table to query.</param>
    /// <param name="partitionKey">The partition key to filter by.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of entities with the specified partition key.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="partitionKey"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<T>> QueryByPartitionKeyAsync<T>(string tableName, string partitionKey, CancellationToken cancellationToken = default) where T : class, ITableEntity, new() {
        Guard.NotBlank(partitionKey, nameof(partitionKey));

        // The SDK quotes the value, so a key containing quotes cannot change the query.
        var filter = Azure.Data.Tables.TableClient.CreateQueryFilter($"PartitionKey eq {partitionKey}");
        return await QueryEntitiesAsync<T>(tableName, filter, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Retrieves all entities from a table.
    /// <para>
    /// Warning: This method retrieves all entities in the table. For large tables, consider using
    /// <see cref="QueryEntitiesAsync{T}"/> with pagination or filtering instead.
    /// </para>
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/> and have a parameterless constructor.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of all entities in the table.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<IEnumerable<T>> GetAllEntitiesAsync<T>(string tableName, CancellationToken cancellationToken = default) where T : class, ITableEntity, new() {
        return await QueryEntitiesAsync<T>(tableName, null, cancellationToken: cancellationToken);
    }
}

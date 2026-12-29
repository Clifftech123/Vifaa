using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Core.Domain.Abstractions;

public partial interface ITableClient {
    /// <summary>
    /// Queries entities from a table using an optional OData filter.
    /// Filters use OData query syntax. For example: "PartitionKey eq 'Sales' and Timestamp gt datetime'2023-01-01T00:00:00Z'".
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/> and have a parameterless constructor.</typeparam>
    /// <param name="tableName">The name of the table to query.</param>
    /// <param name="filter">Optional OData filter expression to apply to the query.</param>
    /// <param name="maxPerPage">Optional maximum number of entities to return per page.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of entities matching the filter criteria.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task<IEnumerable<T>> QueryEntitiesAsync<T>(string tableName, string filter = null, int? maxPerPage = null, CancellationToken cancellationToken = default) where T : class, ITableEntity, new();

    /// <summary>
    /// Queries all entities with a specific partition key.
    /// Querying by partition key is efficient because entities are stored together by partition.
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/> and have a parameterless constructor.</typeparam>
    /// <param name="tableName">The name of the table to query.</param>
    /// <param name="partitionKey">The partition key to filter by.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of entities with the specified partition key.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="partitionKey"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task<IEnumerable<T>> QueryByPartitionKeyAsync<T>(string tableName, string partitionKey, CancellationToken cancellationToken = default) where T : class, ITableEntity, new();

    /// <summary>
    /// Retrieves all entities from a table.
    /// Warning: This method retrieves all entities in the table. For large tables, consider using
    /// <see cref="QueryEntitiesAsync{T}"/> with pagination or filtering instead.
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/> and have a parameterless constructor.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>A collection of all entities in the table.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task<IEnumerable<T>> GetAllEntitiesAsync<T>(string tableName, CancellationToken cancellationToken = default) where T : class, ITableEntity, new();
}

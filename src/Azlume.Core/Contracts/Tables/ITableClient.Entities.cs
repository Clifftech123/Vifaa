using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azlume.Core.Domain.Models;

namespace Azlume.Core.Domain.Abstractions;

/// <summary>
/// Interface for Azure Table Storage operations.
/// Provides comprehensive methods for managing tables and entities.
/// This is a simplified wrapper around the Azure.Data.Tables SDK.
/// </summary>

public partial interface ITableClient : IDisposable {
    /// <summary>
    /// Inserts a new entity into a table.
    /// This operation will fail if an entity with the same PartitionKey and RowKey already exists.
    /// Use <see cref="UpsertEntityAsync{T}"/> to insert or replace an entity.
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/>.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entity">The entity to insert.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> or <paramref name="entity"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails (e.g., entity already exists).</exception>
    Task InsertEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default) where T : class, ITableEntity;

    /// <summary>
    /// Inserts or replaces an entity in a table.
    /// If an entity with the same PartitionKey and RowKey exists, it will be replaced.
    /// Otherwise, a new entity is inserted.
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/>.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entity">The entity to upsert.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> or <paramref name="entity"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task UpsertEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default) where T : class, ITableEntity;

    /// <summary>
    /// Retrieves a single entity from a table by its partition key and row key.
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/> and have a parameterless constructor.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="partitionKey">The partition key of the entity.</param>
    /// <param name="rowKey">The row key of the entity.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task<T> GetEntityAsync<T>(string tableName, string partitionKey, string rowKey, CancellationToken cancellationToken = default) where T : class, ITableEntity, new();

    /// <summary>
    /// Updates an existing entity in a table using merge mode.
    /// Merge mode updates only the properties provided, leaving other properties unchanged.
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/>.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entity">The entity to update.</param>
    /// <param name="eTag">The ETag for optimistic concurrency. Use "*" to ignore ETag checks.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> or <paramref name="entity"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails (e.g., entity not found or ETag mismatch).</exception>
    Task UpdateEntityAsync<T>(string tableName, T entity, string eTag = "*", CancellationToken cancellationToken = default) where T : class, ITableEntity;

    /// <summary>
    /// Deletes an entity from a table.
    /// If the entity does not exist, the operation completes successfully without error.
    /// </summary>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="partitionKey">The partition key of the entity to delete.</param>
    /// <param name="rowKey">The row key of the entity to delete.</param>
    /// <param name="eTag">The ETag for optimistic concurrency. Use "*" to ignore ETag checks.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    Task DeleteEntityAsync(string tableName, string partitionKey, string rowKey, string eTag = "*", CancellationToken cancellationToken = default);
}

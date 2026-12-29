using Azure;
using Azure.Data.Tables;
using Vifaa.Tables.Internal;
using ITableEntity = Vifaa.Tables.Models.ITableEntity;
using AzureTableEntity = Azure.Data.Tables.TableEntity;

namespace Vifaa.Tables;

public partial class TableClient {
    /// <summary>
    /// Inserts a new entity into a table.
    /// <para>
    /// This operation will fail if an entity with the same PartitionKey and RowKey already exists.
    /// Use <see cref="UpsertEntityAsync{T}"/> to insert or replace an entity.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/insert-entity">Insert Entity</see>
    /// </para>
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/>.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entity">The entity to insert.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> or <paramref name="entity"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails (e.g., entity already exists).</exception>
    public async Task InsertEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default) where T : class, ITableEntity {
        Guard.TableName(tableName, nameof(tableName));
        TableEntityValidator.RequireKeys(entity);

        try {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            var tableEntity = TableEntityMapper.ToAzureEntity(entity);
            var response = await tableClient.AddEntityAsync(tableEntity, cancellationToken);
            // So that the same object can be updated again without reading it first.
            entity.ETag = response.Headers.ETag?.ToString();
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to insert entity into table '{tableName}'.");
        }
    }

    /// <summary>
    /// Inserts or replaces an entity in a table.
    /// <para>
    /// If an entity with the same PartitionKey and RowKey exists, it will be replaced.
    /// Otherwise, a new entity is inserted. This uses Replace mode which replaces all properties.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/insert-or-replace-entity">Insert Or Replace Entity</see>
    /// </para>
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/>.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entity">The entity to upsert.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> or <paramref name="entity"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task UpsertEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default) where T : class, ITableEntity {
        Guard.TableName(tableName, nameof(tableName));
        TableEntityValidator.RequireKeys(entity);

        try {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            var tableEntity = TableEntityMapper.ToAzureEntity(entity);
            var response = await tableClient.UpsertEntityAsync(tableEntity, TableUpdateMode.Replace, cancellationToken);
            // So that the same object can be updated again without reading it first.
            entity.ETag = response.Headers.ETag?.ToString();
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to upsert entity into table '{tableName}'.");
        }
    }

    /// <summary>
    /// Retrieves a single entity from a table by its partition key and row key.
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/query-entities">Query Entities</see>
    /// </para>
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/> and have a parameterless constructor.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="partitionKey">The partition key of the entity.</param>
    /// <param name="rowKey">The row key of the entity.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <returns>The entity if found; otherwise, null.</returns>
    /// <exception cref="ArgumentException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task<T> GetEntityAsync<T>(string tableName, string partitionKey, string rowKey, CancellationToken cancellationToken = default) where T : class, ITableEntity, new() {
        Guard.TableName(tableName, nameof(tableName));
        Guard.NotBlank(partitionKey, nameof(partitionKey));
        Guard.NotBlank(rowKey, nameof(rowKey));

        try {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            var response = await tableClient.GetEntityAsync<AzureTableEntity>(partitionKey, rowKey, cancellationToken: cancellationToken);

            return TableEntityMapper.FromAzureEntity<T>(response.Value);
        }
        catch (RequestFailedException ex) when (ex.Status == 404) {
            return null;
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to get entity from table '{tableName}'.");
        }
    }

    /// <summary>
    /// Updates an existing entity in a table using merge mode.
    /// <para>
    /// Merge mode updates only the properties provided, leaving other properties unchanged.
    /// Specify an ETag for optimistic concurrency control, or use "*" to ignore concurrency checks.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/merge-entity">Merge Entity</see>
    /// </para>
    /// </summary>
    /// <typeparam name="T">The type of entity, which must implement <see cref="ITableEntity"/>.</typeparam>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="entity">The entity to update.</param>
    /// <param name="eTag">The version to replace. When null, the entity's own ETag is used, and it is an error if it has none. Use "*" to overwrite any version.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="tableName"/> or <paramref name="entity"/> is null.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails (e.g., entity not found or ETag mismatch).</exception>
    public async Task UpdateEntityAsync<T>(string tableName, T entity, string eTag = null, CancellationToken cancellationToken = default) where T : class, ITableEntity {
        Guard.TableName(tableName, nameof(tableName));
        TableEntityValidator.RequireKeys(entity);
        var expected = TableEntityValidator.RequireETag(entity, eTag);

        try {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            var tableEntity = TableEntityMapper.ToAzureEntity(entity);
            var response = await tableClient.UpdateEntityAsync(tableEntity, new ETag(expected), TableUpdateMode.Merge, cancellationToken);
            // So that the same object can be updated again without reading it first.
            entity.ETag = response.Headers.ETag?.ToString();
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to update entity in table '{tableName}'.");
        }
    }

    /// <summary>
    /// Deletes an entity from a table.
    /// <para>
    /// Specify an ETag for optimistic concurrency control, or use "*" to ignore concurrency checks.
    /// If the entity does not exist, the operation completes successfully without error.
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/delete-entity1">Delete Entity</see>
    /// </para>
    /// </summary>
    /// <param name="tableName">The name of the table.</param>
    /// <param name="partitionKey">The partition key of the entity to delete.</param>
    /// <param name="rowKey">The row key of the entity to delete.</param>
    /// <param name="eTag">The ETag for optimistic concurrency. Use "*" to ignore ETag checks.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
    /// <exception cref="ArgumentException">Thrown when any parameter is null or empty.</exception>
    /// <exception cref="AzureStorageException">Thrown when the operation fails.</exception>
    public async Task DeleteEntityAsync(string tableName, string partitionKey, string rowKey, string eTag = "*", CancellationToken cancellationToken = default) {
        Guard.TableName(tableName, nameof(tableName));
        Guard.NotBlank(partitionKey, nameof(partitionKey));
        Guard.NotBlank(rowKey, nameof(rowKey));

        try {
            var tableClient = _tableServiceClient.GetTableClient(tableName);
            await tableClient.DeleteEntityAsync(partitionKey, rowKey, new ETag(eTag), cancellationToken);
        }
        catch (RequestFailedException ex) when (ex.Status == 404) {
            // Entity doesn't exist, ignore
        }
        catch (RequestFailedException ex) {
            throw StorageErrors.From(ex, $"Failed to delete entity from table '{tableName}'.");
        }
    }
}

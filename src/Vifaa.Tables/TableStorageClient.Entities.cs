namespace Vifaa.Tables;

public partial class TableStorageClient {
    /// <summary>
    /// The <see cref="AddEntityAsync"/> operation adds a new entity. It fails if an entity with the same keys
    /// exists.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="entity">
    /// The entity. Its <c>ETag</c> is updated to the stored version.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task AddEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity {
        var table = GetTable(tableName);
        TableKeys.Require(entity);
        var stored = TableEntityMapper.ToTableEntity(entity);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => table.AddEntityAsync(stored, cancellationToken),
            $"Failed to add an entity to table '{tableName}'.", cancellationToken).ConfigureAwait(false);
        // So that the same object can be updated again without reading it first.
        entity.ETag = response.Headers.ETag?.ToString();
    }

    /// <summary>
    /// The <see cref="UpsertEntityAsync"/> operation adds an entity, or replaces the one with the same keys,
    /// whatever its version.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="entity">
    /// The entity. Its <c>ETag</c> is updated to the stored version.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task UpsertEntityAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity {
        var table = GetTable(tableName);
        TableKeys.Require(entity);
        var stored = TableEntityMapper.ToTableEntity(entity);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => table.UpsertEntityAsync(stored, TableUpdateMode.Replace, cancellationToken),
            $"Failed to upsert an entity into table '{tableName}'.", cancellationToken).ConfigureAwait(false);
        // So that the same object can be updated again without reading it first.
        entity.ETag = response.Headers.ETag?.ToString();
    }

    /// <summary>
    /// The <see cref="UpdateEntityAsync"/> operation merges the properties of an entity into the stored one, if
    /// it has not changed since you read it.
    /// A property that is null is left as it was. To remove a value, use UpsertEntityAsync, which replaces the
    /// whole entity.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="entity">
    /// The entity. Its <c>ETag</c> is updated to the stored version.
    /// </param>
    /// <param name="ifMatch">
    /// The version to replace. The entity's own <c>ETag</c> is used when this is not set. Pass <c>"*"</c> to
    /// overwrite any version.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name is not valid, or neither <paramref name="ifMatch"/> nor the entity has an ETag.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task UpdateEntityAsync<T>(string tableName, T entity, string? ifMatch = null, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity {
        var table = GetTable(tableName);
        TableKeys.Require(entity);
        var expected = TableKeys.RequireETag(entity, ifMatch);
        var stored = TableEntityMapper.ToTableEntity(entity);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => table.UpdateEntityAsync(stored, expected, TableUpdateMode.Merge, cancellationToken),
            $"Failed to update an entity in table '{tableName}'.", cancellationToken).ConfigureAwait(false);
        // So that the same object can be updated again without reading it first.
        entity.ETag = response.Headers.ETag?.ToString();
    }

    /// <summary>
    /// The <see cref="GetEntityAsync"/> operation reads one entity by its keys. It throws if there is none.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity. It must have a public parameterless constructor.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key of the entity.
    /// </param>
    /// <param name="rowKey">
    /// The row key of the entity.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// The entity, as a <typeparamref name="T"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<T> GetEntityAsync<T>(string tableName, string partitionKey, string rowKey, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity, new() {
        var table = GetTable(tableName);
        TableKeys.Require(partitionKey, rowKey);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => table.GetEntityAsync<TableEntity>(partitionKey, rowKey, cancellationToken: cancellationToken),
            $"Failed to get an entity from table '{tableName}'.", cancellationToken).ConfigureAwait(false);
        return TableEntityMapper.ToEntity<T>(response.Value);
    }

    /// <summary>
    /// The <see cref="GetEntityIfExistsAsync"/> operation reads one entity by its keys, if it exists.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity. It must have a public parameterless constructor.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key of the entity.
    /// </param>
    /// <param name="rowKey">
    /// The row key of the entity.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// The entity, or <c>null</c> if there is none.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<T?> GetEntityIfExistsAsync<T>(string tableName, string partitionKey, string rowKey, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity, new() {
        var table = GetTable(tableName);
        TableKeys.Require(partitionKey, rowKey);
        var response = await StorageRequestExecutor.ExecuteOrNullAsync(
            () => table.GetEntityAsync<TableEntity>(partitionKey, rowKey, cancellationToken: cancellationToken),
            TableErrorCode.ResourceNotFound.ToString(),
            $"Failed to get an entity from table '{tableName}'.", cancellationToken).ConfigureAwait(false);
        return response == null ? null : TableEntityMapper.ToEntity<T>(response.Value);
    }

    /// <summary>
    /// The <see cref="DeleteEntityAsync"/> operation deletes an entity, if it exists.
    /// </summary>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key of the entity.
    /// </param>
    /// <param name="rowKey">
    /// The row key of the entity.
    /// </param>
    /// <param name="ifMatch">
    /// Optional. Delete only if the entity is still this version. Any version is deleted when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the entity was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> DeleteEntityAsync(string tableName, string partitionKey, string rowKey, string? ifMatch = null, CancellationToken cancellationToken = default) {
        var table = GetTable(tableName);
        TableKeys.Require(partitionKey, rowKey);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => table.DeleteEntityAsync(partitionKey, rowKey, TableKeys.ToETag(ifMatch), cancellationToken),
            $"Failed to delete an entity from table '{tableName}'.", cancellationToken).ConfigureAwait(false);
        return response.Status != 404;
    }
}

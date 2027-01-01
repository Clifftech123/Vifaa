namespace Vifaa.Tables;

public partial class TableStorageClient {
    /// <summary>
    /// The <see cref="QueryEntitiesAsync"/> operation returns an async sequence of the entities that match a
    /// filter. Build filters from user input with <see cref="TableStorageFilter.Create"/>, which
    /// quotes the values.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity. It must have a public parameterless constructor.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="filter">
    /// Optional. An OData filter. Every entity is returned when this is not set.
    /// </param>
    /// <param name="maxPerPage">
    /// Optional. The most entities Azure returns in one page.
    /// </param>
    /// <param name="select">
    /// Optional. The names of the properties to return, to read less. The keys, timestamp and ETag always come back.
    /// <c>null</c>, the default, returns every property.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the entities, fetched from Azure page by page as you read them.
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
    public IAsyncEnumerable<T> QueryEntitiesAsync<T>(string tableName, string? filter = null, int? maxPerPage = null, IEnumerable<string>? select = null, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity, new() {
        var table = GetTable(tableName);
        return StorageRequestExecutor.StreamAsync(
            table.QueryAsync<TableEntity>(filter, maxPerPage, select, cancellationToken),
            TableEntityMapper.ToEntity<T>,
            $"Failed to query entities in table '{tableName}'.",
            cancellationToken);
    }

    /// <summary>
    /// The <see cref="GetPartitionEntitiesAsync"/> operation returns an async sequence of the entities in one
    /// partition.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the entity. It must have a public parameterless constructor.
    /// </typeparam>
    /// <param name="tableName">
    /// The name of the table: 3 to 63 letters and numbers, starting with a letter.
    /// </param>
    /// <param name="partitionKey">
    /// The partition to read.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the entities in the partition.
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
    public IAsyncEnumerable<T> GetPartitionEntitiesAsync<T>(string tableName, string partitionKey, CancellationToken cancellationToken = default)
        where T : class, ITableStorageEntity, new() {
        if (partitionKey == null) throw new ArgumentNullException(nameof(partitionKey));

        // The SDK quotes the value, so a key containing quotes cannot change the query.
        var filter = TableClient.CreateQueryFilter($"PartitionKey eq {partitionKey}");
        return QueryEntitiesAsync<T>(tableName, filter, cancellationToken: cancellationToken);
    }
}

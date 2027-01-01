namespace Vifaa.CosmosDB;

/// <summary>
/// Reads, writes, patches, queries and deletes the items of an Azure Cosmos DB database, in transactions when
/// needed, and follows the changes of its containers.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddCosmosItems(...)</c> and inject this interface.</para>
/// <para>To create databases and containers and change their throughput, use <see cref="ICosmosManagementClient"/>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/cosmosdb.md">the Vifaa Cosmos DB guide</see>.</para>
/// </remarks>
public interface ICosmosItemClient {
    /// <summary>
    /// The <see cref="GetItemAsync"/> operation reads one item by its id and partition key. It throws if there
    /// is none.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects reads it with System.Text.Json, using camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="id">
    /// The <c>id</c> of the item.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key value of the item. A string, number or boolean.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// The item, as a <typeparamref name="T"/>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<T> GetItemAsync<T>(string containerName, string id, CosmosPartitionKey partitionKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetItemIfExistsAsync"/> operation reads one item by its id and partition key, if it
    /// exists.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects reads it with System.Text.Json, using camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="id">
    /// The <c>id</c> of the item.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key value of the item. A string, number or boolean.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// The item, or the default value of <typeparamref name="T"/> if there is none.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<T?> GetItemIfExistsAsync<T>(string containerName, string id, CosmosPartitionKey partitionKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="QueryItemsAsync"/> operation returns an async sequence of every item a query matches,
    /// read page by page.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects reads it with System.Text.Json, using camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="query">
    /// The query. Pass values as parameters, never inside the text.
    /// </param>
    /// <param name="partitionKey">
    /// Optional. Query one partition. Every partition is queried when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the items.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    IAsyncEnumerable<T> QueryItemsAsync<T>(string containerName, CosmosItemQuery query, CosmosPartitionKey? partitionKey = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetItemsPageAsync"/> operation reads one page of a query, for paging across requests.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects reads it with System.Text.Json, using camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="query">
    /// The query. Pass values as parameters, never inside the text.
    /// </param>
    /// <param name="pageSize">
    /// The most items in the page. Azure can return fewer, even when more remain.
    /// </param>
    /// <param name="continuationToken">
    /// Optional. The token of the previous page. The first page is read when this is not set.
    /// </param>
    /// <param name="partitionKey">
    /// Optional. Query one partition. Every partition is queried when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="CosmosItemPage{T}"/> with the items and the token for the next page.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="pageSize"/> is less than 1.
    /// </exception>
    Task<CosmosItemPage<T>> GetItemsPageAsync<T>(string containerName, CosmosItemQuery query, int pageSize, string? continuationToken = null, CosmosPartitionKey? partitionKey = null, CancellationToken cancellationToken = default);

    // Writes

    /// <summary>
    /// The <see cref="CreateItemAsync"/> operation creates an item. It fails if an item with the same <c>id</c>
    /// exists in the partition.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects writes and reads it with System.Text.Json, using
    /// camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="item">
    /// The item. It needs an <c>id</c> property and the property the container is partitioned on.
    /// </param>
    /// <param name="partitionKey">
    /// Optional. The partition key value of the item. It is read from the item when this is <c>null</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="CosmosItemResult{T}"/> with the stored item, its ETag and the request units used.
    /// </returns>
    /// <remarks>
    /// Azure answers 409 <c>Conflict</c> when the item exists. An <see cref="AzureServiceException"/> will be
    /// thrown if a failure occurs. It carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<CosmosItemResult<T>> CreateItemAsync<T>(string containerName, T item, CosmosPartitionKey? partitionKey = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="UpsertItemAsync"/> operation creates an item, or replaces it when one with the same <c>id
    ///</c> exists in the partition.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects writes and reads it with System.Text.Json, using
    /// camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="item">
    /// The item. It needs an <c>id</c> property and the property the container is partitioned on.
    /// </param>
    /// <param name="partitionKey">
    /// Optional. The partition key value of the item. It is read from the item when this is <c>null</c>.
    /// </param>
    /// <param name="ifMatchETag">
    /// Optional. The ETag the item must still have, from an earlier read or write. When someone changed the item
    /// since, Azure answers 412 <c>PreconditionFailed</c> and nothing is written.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="CosmosItemResult{T}"/> with the stored item, its ETag and the request units used.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<CosmosItemResult<T>> UpsertItemAsync<T>(string containerName, T item, CosmosPartitionKey? partitionKey = null, string? ifMatchETag = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReplaceItemAsync"/> operation replaces an item that exists. It fails if there is none.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects writes and reads it with System.Text.Json, using
    /// camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="id">
    /// The <c>id</c> of the item.
    /// </param>
    /// <param name="item">
    /// The item. It needs an <c>id</c> property and the property the container is partitioned on.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key value of the item. A string, number or boolean, or a
    /// <see cref="CosmosPartitionKey.Hierarchical"/> key.
    /// </param>
    /// <param name="ifMatchETag">
    /// Optional. The ETag the item must still have, from an earlier read or write. When someone changed the item
    /// since, Azure answers 412 <c>PreconditionFailed</c> and nothing is written.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="CosmosItemResult{T}"/> with the stored item, its ETag and the request units used.
    /// </returns>
    /// <remarks>
    /// Azure answers 404 <c>NotFound</c> when there is no such item. An <see cref="AzureServiceException"/> will
    /// be thrown if a failure occurs. It carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<CosmosItemResult<T>> ReplaceItemAsync<T>(string containerName, string id, T item, CosmosPartitionKey partitionKey, string? ifMatchETag = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="PatchItemAsync"/> operation changes some properties of an item in Azure, without reading and
    /// sending the whole item, such as <c>PatchOperation.Increment("/stock", -1)</c>.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects writes and reads it with System.Text.Json, using
    /// camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="id">
    /// The <c>id</c> of the item.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key value of the item. A string, number or boolean, or a
    /// <see cref="CosmosPartitionKey.Hierarchical"/> key.
    /// </param>
    /// <param name="operations">
    /// Up to 10 operations: add, set, replace, remove, increment or move. They are applied together, in order.
    /// </param>
    /// <param name="filterPredicate">
    /// Optional. A condition the item must meet, such as <c>FROM c WHERE c.stock &gt; 0</c>. Otherwise Azure
    /// answers 412 and nothing changes.
    /// </param>
    /// <param name="ifMatchETag">
    /// Optional. The ETag the item must still have, from an earlier read or write. When someone changed the item
    /// since, Azure answers 412 <c>PreconditionFailed</c> and nothing is written.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="CosmosItemResult{T}"/> with the changed item, its ETag and the request units used.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<CosmosItemResult<T>> PatchItemAsync<T>(string containerName, string id, CosmosPartitionKey partitionKey, IReadOnlyList<PatchOperation> operations, string? filterPredicate = null, string? ifMatchETag = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteItemAsync"/> operation deletes an item, if it exists.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="id">
    /// The <c>id</c> of the item.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key value of the item. A string, number or boolean, or a
    /// <see cref="CosmosPartitionKey.Hierarchical"/> key.
    /// </param>
    /// <param name="ifMatchETag">
    /// Optional. The ETag the item must still have, from an earlier read or write. When someone changed the item
    /// since, Azure answers 412 <c>PreconditionFailed</c> and nothing is written.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the item was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<bool> DeleteItemAsync(string containerName, string id, CosmosPartitionKey partitionKey, string? ifMatchETag = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetItemsAsync"/> operation reads many items by their ids and partition keys in one call, for
    /// less than a query costs.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects writes and reads it with System.Text.Json, using
    /// camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="items">
    /// The ids and partition key values of the items.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of the items found. Items that do not exist are left out.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<T>> GetItemsAsync<T>(string containerName, IReadOnlyList<(string Id, CosmosPartitionKey PartitionKey)> items, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="DeleteAllItemsByPartitionKeyAsync"/> operation deletes every item with a partition key value,
    /// such as all the data of one tenant. Azure deletes them in the background.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key value of the item. A string, number or boolean, or a
    /// <see cref="CosmosPartitionKey.Hierarchical"/> key.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// The account needs the delete-by-partition-key feature, which is in preview. The work uses at most 10% of the
    /// container's throughput. An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It
    /// carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task DeleteAllItemsByPartitionKeyAsync(string containerName, CosmosPartitionKey partitionKey, CancellationToken cancellationToken = default);

    // Transactional batches

    /// <summary>
    /// The <see cref="ExecuteBatchAsync"/> operation runs up to 100 operations on items of one partition key as one
    /// transaction: all of them succeed, or none.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="partitionKey">
    /// The partition key value that every item of the batch has.
    /// </param>
    /// <param name="addOperations">
    /// Adds the operations, such as <c>batch =&gt; batch.CreateItem(order).ReplaceItem(stock.Id, stock)</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="CosmosBatchOperationResult"/>, one for each operation, in
    /// order.
    /// </returns>
    /// <remarks>
    /// When an operation fails, nothing is changed and the exception says which operation failed, with its status,
    /// such as 409 for an item that exists. An <see cref="AzureServiceException"/> will be thrown if a failure
    /// occurs. It carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<IReadOnlyList<CosmosBatchOperationResult>> ExecuteBatchAsync(string containerName, CosmosPartitionKey partitionKey, Action<TransactionalBatch> addOperations, CancellationToken cancellationToken = default);

    // Change feed

    /// <summary>
    /// The <see cref="GetChangesPageAsync"/> operation reads the next page of items created or changed in a
    /// container, in the order of the changes within each partition key.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects writes and reads it with System.Text.Json, using
    /// camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="continuationToken">
    /// Optional. The token of the previous page, to continue from there. When it is set, <paramref name="start"/>
    /// is ignored.
    /// </param>
    /// <param name="start">
    /// Optional. Where a new read starts. The default is <see cref="CosmosChangeFeedStart.Beginning"/>.
    /// </param>
    /// <param name="pageSize">
    /// Optional. The most items to return. Azure decides when this is <c>null</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="CosmosChangePage{T}"/> with the changes and the token to continue with.
    /// </returns>
    /// <remarks>
    /// Each item appears in its latest state, so a change made twice between reads appears once. Deletes are not
    /// included: mark items as deleted and let a time-to-live remove them, to see them in the feed. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="pageSize"/> is less than 1.
    /// </exception>
    Task<CosmosChangePage<T>> GetChangesPageAsync<T>(string containerName, string? continuationToken = null, CosmosChangeFeedStart? start = null, int? pageSize = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ProcessChangesAsync"/> operation reads the changes of a container continuously and passes
    /// them to <paramref name="changesHandler"/>, until <paramref name="cancellationToken"/> is cancelled. It keeps
    /// its progress, so a restarted processor continues where it stopped.
    /// </summary>
    /// <typeparam name="T">
    /// The type of the item. A client that Vifaa connects writes and reads it with System.Text.Json, using
    /// camelCase names.
    /// </typeparam>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="leaseContainerName">
    /// The name of a container, partitioned on <c>/id</c>, where the processor keeps its progress. Create it
    /// first.
    /// </param>
    /// <param name="processorName">
    /// A name for the processor. Instances with the same name share the work.
    /// </param>
    /// <param name="instanceName">
    /// A name for this instance, such as the machine name. Instances with the same processor name share the
    /// partitions.
    /// </param>
    /// <param name="changesHandler">
    /// Handles a batch of changed items. When it throws, the same batch is passed again.
    /// </param>
    /// <param name="errorHandler">
    /// Optional. Is told about failures, such as a handler that threw, so that you can log them.
    /// </param>
    /// <param name="start">
    /// Optional. Where a processor without saved progress starts. The default is
    /// <see cref="CosmosChangeFeedStart.Now"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancel this <see cref="CancellationToken"/> to stop. The operation then stops the processor and completes
    /// without an exception.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that runs for as long as changes are processed.
    /// </returns>
    /// <remarks>
    /// Changes are delivered at least once, so handling a change twice must be safe. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task ProcessChangesAsync<T>(string containerName, string leaseContainerName, string processorName, string instanceName, Func<IReadOnlyCollection<T>, CancellationToken, Task> changesHandler, Func<Exception, Task>? errorHandler = null, CosmosChangeFeedStart? start = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetRemainingChangesAsync"/> operation estimates how many changes a processor still has to
    /// handle, to watch whether it keeps up.
    /// </summary>
    /// <param name="containerName">
    /// The name of the container.
    /// </param>
    /// <param name="leaseContainerName">
    /// The name of a container, partitioned on <c>/id</c>, where the processor keeps its progress. Create it
    /// first.
    /// </param>
    /// <param name="processorName">
    /// A name for the processor. Instances with the same name share the work.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="long"/> with the estimated number of changes left, across all partitions.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, identifier or setting is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<long> GetRemainingChangesAsync(string containerName, string leaseContainerName, string processorName, CancellationToken cancellationToken = default);
}

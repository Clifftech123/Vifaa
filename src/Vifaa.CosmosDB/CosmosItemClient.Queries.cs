namespace Vifaa.CosmosDB;

public partial class CosmosItemClient {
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
    public IAsyncEnumerable<T> QueryItemsAsync<T>(string containerName, CosmosItemQuery query, CosmosPartitionKey? partitionKey = null, CancellationToken cancellationToken = default) {
        GetContainer(containerName);
        if (query == null) throw new ArgumentNullException(nameof(query));
        return ReadAllAsync(
            () => CreateIterator<T>(containerName, query, partitionKey, null, null), containerName, cancellationToken);
    }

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
    public async Task<CosmosItemPage<T>> GetItemsPageAsync<T>(string containerName, CosmosItemQuery query, int pageSize, string? continuationToken = null, CosmosPartitionKey? partitionKey = null, CancellationToken cancellationToken = default) {
        if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize), "A page holds at least one item.");
        using var iterator = CreateIterator<T>(containerName, query, partitionKey, pageSize, continuationToken);
        if (!iterator.HasMoreResults) return new CosmosItemPage<T>(Array.Empty<T>(), null, 0);

        var page = await CosmosRequestExecutor.ExecuteAsync(
            () => iterator.ReadNextAsync(cancellationToken),
            $"Failed to query container '{containerName}'.").ConfigureAwait(false);
        return new CosmosItemPage<T>(page.Resource.ToList(), page.ContinuationToken, page.RequestCharge);
    }

    private FeedIterator<T> CreateIterator<T>(
        string containerName, CosmosItemQuery query, CosmosPartitionKey? partitionKey, int? pageSize, string? continuationToken) {
        var container = GetContainer(containerName);
        if (query == null) throw new ArgumentNullException(nameof(query));

        var options = new QueryRequestOptions { MaxItemCount = pageSize, PartitionKey = partitionKey?.ToPartitionKey() };
        return container.GetItemQueryIterator<T>(CosmosQueryDefinitionMapper.ToQueryDefinition(query), continuationToken, options);
    }

    private static async IAsyncEnumerable<T> ReadAllAsync<T>(
        Func<FeedIterator<T>> createIterator, string containerName, [EnumeratorCancellation] CancellationToken cancellationToken) {
        // An iterator can be read once, so each enumeration needs its own.
        using (var iterator = createIterator()) {
            while (iterator.HasMoreResults) {
                var page = await CosmosRequestExecutor.ExecuteAsync(
                    () => iterator.ReadNextAsync(cancellationToken),
                    $"Failed to query container '{containerName}'.").ConfigureAwait(false);
                foreach (var item in page)
                    yield return item;
            }
        }
    }
}

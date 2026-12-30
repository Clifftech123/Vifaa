namespace Vifaa.CosmosDB;

/// <summary>Reads items from Azure Cosmos DB by partition key, and pages through queries.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddCosmosItems(...)</c> and inject this interface.</para>
/// <para>Hierarchical partition keys are not supported.</para>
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
}

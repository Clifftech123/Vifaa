namespace Vifaa.CosmosDB;

public partial class CosmosItemClient {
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
    public async Task<T> GetItemAsync<T>(string containerName, string id, CosmosPartitionKey partitionKey, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        Guard.Identifier(id, nameof(id));
        var response = await CosmosRequestExecutor.ExecuteAsync(
            () => container.ReadItemAsync<T>(id, partitionKey.ToPartitionKey(), cancellationToken: cancellationToken),
            $"Failed to read item '{id}' from container '{containerName}'.").ConfigureAwait(false);
        return response.Resource;
    }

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
    public async Task<T?> GetItemIfExistsAsync<T>(string containerName, string id, CosmosPartitionKey partitionKey, CancellationToken cancellationToken = default) {
        try {
            return await GetItemAsync<T>(containerName, id, partitionKey, cancellationToken).ConfigureAwait(false);
        }
        // Sub status 0 is a missing item. A missing database or container is a real failure.
        catch (AzureServiceException error) when (error.InnerException is CosmosException { StatusCode: HttpStatusCode.NotFound, SubStatusCode: 0 }) {
            return default;
        }
    }
}

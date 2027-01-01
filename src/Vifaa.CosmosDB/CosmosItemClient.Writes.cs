namespace Vifaa.CosmosDB;

public partial class CosmosItemClient {
    /// <inheritdoc/>
    public async Task<CosmosItemResult<T>> CreateItemAsync<T>(string containerName, T item, CosmosPartitionKey? partitionKey = null, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        RequireItem(item);
        var response = await CosmosRequestExecutor.ExecuteAsync(
            () => container.CreateItemAsync(item, partitionKey?.ToPartitionKey(), cancellationToken: cancellationToken),
            $"Failed to create an item in container '{containerName}'.").ConfigureAwait(false);
        return ToResult(response);
    }

    /// <inheritdoc/>
    public async Task<CosmosItemResult<T>> UpsertItemAsync<T>(string containerName, T item, CosmosPartitionKey? partitionKey = null, string? ifMatchETag = null, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        RequireItem(item);
        var response = await CosmosRequestExecutor.ExecuteAsync(
            () => container.UpsertItemAsync(item, partitionKey?.ToPartitionKey(), IfMatch(ifMatchETag), cancellationToken),
            $"Failed to write an item to container '{containerName}'.").ConfigureAwait(false);
        return ToResult(response);
    }

    /// <inheritdoc/>
    public async Task<CosmosItemResult<T>> ReplaceItemAsync<T>(string containerName, string id, T item, CosmosPartitionKey partitionKey, string? ifMatchETag = null, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        Guard.Identifier(id, nameof(id));
        RequireItem(item);
        var response = await CosmosRequestExecutor.ExecuteAsync(
            () => container.ReplaceItemAsync(item, id, partitionKey.ToPartitionKey(), IfMatch(ifMatchETag), cancellationToken),
            $"Failed to replace item '{id}' in container '{containerName}'.").ConfigureAwait(false);
        return ToResult(response);
    }

    /// <inheritdoc/>
    public async Task<CosmosItemResult<T>> PatchItemAsync<T>(string containerName, string id, CosmosPartitionKey partitionKey, IReadOnlyList<PatchOperation> operations, string? filterPredicate = null, string? ifMatchETag = null, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        Guard.Identifier(id, nameof(id));
        if (operations == null) throw new ArgumentNullException(nameof(operations));
        if (operations.Count is 0 or > MaxPatchOperations)
            throw new ArgumentException($"Give 1 to {MaxPatchOperations} operations.", nameof(operations));
        var options = new PatchItemRequestOptions { FilterPredicate = filterPredicate, IfMatchEtag = ifMatchETag };
        var response = await CosmosRequestExecutor.ExecuteAsync(
            () => container.PatchItemAsync<T>(id, partitionKey.ToPartitionKey(), operations, options, cancellationToken),
            $"Failed to patch item '{id}' in container '{containerName}'.").ConfigureAwait(false);
        return ToResult(response);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteItemAsync(string containerName, string id, CosmosPartitionKey partitionKey, string? ifMatchETag = null, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        Guard.Identifier(id, nameof(id));
        try {
            await CosmosRequestExecutor.ExecuteAsync(
                () => container.DeleteItemStreamAsync(id, partitionKey.ToPartitionKey(), IfMatch(ifMatchETag), cancellationToken).EnsureSuccessAsync(),
                $"Failed to delete item '{id}' from container '{containerName}'.").ConfigureAwait(false);
            return true;
        }
        // Sub status 0 is a missing item. A missing database or container is a real failure.
        catch (AzureServiceException error) when (error.InnerException is CosmosException { StatusCode: HttpStatusCode.NotFound, SubStatusCode: 0 }) {
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<T>> GetItemsAsync<T>(string containerName, IReadOnlyList<(string Id, CosmosPartitionKey PartitionKey)> items, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        if (items == null) throw new ArgumentNullException(nameof(items));
        if (items.Count == 0) return [];
        foreach (var (id, _) in items) Guard.Identifier(id, nameof(items));
        var keys = items.Select(item => (item.Id, item.PartitionKey.ToPartitionKey())).ToList();
        var response = await CosmosRequestExecutor.ExecuteAsync(
            () => container.ReadManyItemsAsync<T>(keys, cancellationToken: cancellationToken),
            $"Failed to read items from container '{containerName}'.").ConfigureAwait(false);
        return response.Resource.ToList();
    }

    /// <inheritdoc/>
    public async Task DeleteAllItemsByPartitionKeyAsync(string containerName, CosmosPartitionKey partitionKey, CancellationToken cancellationToken = default) {
        var container = GetContainer(containerName);
        await CosmosRequestExecutor.ExecuteAsync(
            () => container.DeleteAllItemsByPartitionKeyStreamAsync(partitionKey.ToPartitionKey(), cancellationToken: cancellationToken).EnsureSuccessAsync(),
            $"Failed to delete the items of a partition key in container '{containerName}'.").ConfigureAwait(false);
    }

    // https://learn.microsoft.com/azure/cosmos-db/partial-document-update
    private const int MaxPatchOperations = 10;

    private static void RequireItem<T>(T item) {
        if (item == null) throw new ArgumentNullException(nameof(item));
    }

    private static ItemRequestOptions? IfMatch(string? eTag) => eTag == null ? null : new ItemRequestOptions { IfMatchEtag = eTag };

    private static CosmosItemResult<T> ToResult<T>(ItemResponse<T> response) => new(response.Resource, response.ETag, response.RequestCharge);
}

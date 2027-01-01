namespace Vifaa.CosmosDB;

public partial class CosmosManagementClient {
    /// <inheritdoc/>
    public async Task<bool> CreateContainerIfNotExistsAsync(string databaseName, ContainerProperties properties, ThroughputProperties? throughput = null, CancellationToken cancellationToken = default) {
        if (properties == null) throw new ArgumentNullException(nameof(properties));
        Guard.Identifier(properties.Id, nameof(properties));
        var database = GetDatabase(databaseName);
        var response = await CosmosRequestExecutor.ExecuteAsync(
            () => database.CreateContainerIfNotExistsAsync(properties, throughput, cancellationToken: cancellationToken),
            $"Failed to create container '{properties.Id}' in database '{databaseName}'.").ConfigureAwait(false);
        return response.StatusCode == HttpStatusCode.Created;
    }

    /// <inheritdoc/>
    public async Task<ContainerProperties> GetContainerAsync(string databaseName, string containerName, CancellationToken cancellationToken = default) {
        var container = GetContainer(databaseName, containerName);
        var response = await CosmosRequestExecutor.ExecuteAsync(() => container.ReadContainerAsync(cancellationToken: cancellationToken),
            $"Failed to read container '{containerName}' of database '{databaseName}'.").ConfigureAwait(false);
        return response.Resource;
    }

    /// <inheritdoc/>
    public async Task<ContainerProperties> ReplaceContainerAsync(string databaseName, ContainerProperties properties, CancellationToken cancellationToken = default) {
        if (properties == null) throw new ArgumentNullException(nameof(properties));
        var container = GetContainer(databaseName, properties.Id);
        var response = await CosmosRequestExecutor.ExecuteAsync(() => container.ReplaceContainerAsync(properties, cancellationToken: cancellationToken),
            $"Failed to change container '{properties.Id}' of database '{databaseName}'.").ConfigureAwait(false);
        return response.Resource;
    }

    /// <inheritdoc/>
    public Task<bool> DeleteContainerAsync(string databaseName, string containerName, CancellationToken cancellationToken = default) {
        var container = GetContainer(databaseName, containerName);
        return DeleteIfExistsAsync(() => container.DeleteContainerStreamAsync(cancellationToken: cancellationToken),
            $"Failed to delete container '{containerName}' of database '{databaseName}'.");
    }

    /// <inheritdoc/>
    public Task<bool> ContainerExistsAsync(string databaseName, string containerName, CancellationToken cancellationToken = default) {
        var container = GetContainer(databaseName, containerName);
        return ExistsAsync(() => container.ReadContainerStreamAsync(cancellationToken: cancellationToken),
            $"Failed to check whether container '{containerName}' of database '{databaseName}' exists.");
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<ContainerProperties> GetContainersAsync(string databaseName, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        return ReadAllAsync(() => database.GetContainerQueryIterator<ContainerProperties>(), $"Failed to list the containers of database '{databaseName}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ThroughputProperties?> GetContainerThroughputAsync(string databaseName, string containerName, CancellationToken cancellationToken = default) {
        var container = GetContainer(databaseName, containerName);
        return ReadThroughputAsync(() => container.ReadThroughputAsync(requestOptions: null, cancellationToken),
            $"Failed to read the throughput of container '{containerName}' of database '{databaseName}'.");
    }

    /// <inheritdoc/>
    public async Task SetContainerThroughputAsync(string databaseName, string containerName, ThroughputProperties throughput, CancellationToken cancellationToken = default) {
        var container = GetContainer(databaseName, containerName);
        if (throughput == null) throw new ArgumentNullException(nameof(throughput));
        await CosmosRequestExecutor.ExecuteAsync(() => container.ReplaceThroughputAsync(throughput, cancellationToken: cancellationToken),
            $"Failed to change the throughput of container '{containerName}' of database '{databaseName}'.").ConfigureAwait(false);
    }
}

namespace Vifaa.CosmosDB;

public partial class CosmosManagementClient {
    /// <inheritdoc/>
    public async Task<bool> CreateDatabaseIfNotExistsAsync(string databaseName, ThroughputProperties? throughput = null, CancellationToken cancellationToken = default) {
        Guard.Identifier(databaseName, nameof(databaseName));
        var response = await CosmosRequestExecutor.ExecuteAsync(
            () => _cosmosClient.CreateDatabaseIfNotExistsAsync(databaseName, throughput, cancellationToken: cancellationToken),
            $"Failed to create database '{databaseName}'.").ConfigureAwait(false);
        return response.StatusCode == HttpStatusCode.Created;
    }

    /// <inheritdoc/>
    public Task<bool> DeleteDatabaseAsync(string databaseName, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        return DeleteIfExistsAsync(() => database.DeleteStreamAsync(cancellationToken: cancellationToken), $"Failed to delete database '{databaseName}'.");
    }

    /// <inheritdoc/>
    public Task<bool> DatabaseExistsAsync(string databaseName, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        return ExistsAsync(() => database.ReadStreamAsync(cancellationToken: cancellationToken), $"Failed to check whether database '{databaseName}' exists.");
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<DatabaseProperties> GetDatabasesAsync(CancellationToken cancellationToken = default) =>
        ReadAllAsync(() => _cosmosClient.GetDatabaseQueryIterator<DatabaseProperties>(), "Failed to list databases.", cancellationToken);

    /// <inheritdoc/>
    public Task<ThroughputProperties?> GetDatabaseThroughputAsync(string databaseName, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        return ReadThroughputAsync(() => database.ReadThroughputAsync(requestOptions: null, cancellationToken),
            $"Failed to read the throughput of database '{databaseName}'.");
    }

    /// <inheritdoc/>
    public async Task SetDatabaseThroughputAsync(string databaseName, ThroughputProperties throughput, CancellationToken cancellationToken = default) {
        var database = GetDatabase(databaseName);
        if (throughput == null) throw new ArgumentNullException(nameof(throughput));
        await CosmosRequestExecutor.ExecuteAsync(() => database.ReplaceThroughputAsync(throughput, cancellationToken: cancellationToken),
            $"Failed to change the throughput of database '{databaseName}'.").ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<AccountProperties> GetAccountPropertiesAsync(CancellationToken cancellationToken = default) {
        cancellationToken.ThrowIfCancellationRequested();
        return await CosmosRequestExecutor.ExecuteAsync(() => _cosmosClient.ReadAccountAsync(), "Failed to read the account properties.").ConfigureAwait(false);
    }
}

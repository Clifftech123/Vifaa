using Azure.Core;

namespace Vifaa.CosmosDB;

/// <summary>The <see cref="ICosmosManagementClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>
/// <para>One instance is safe to share between threads, so register it as a singleton.</para>
/// <para>The class is split into one file per feature, such as <c>CosmosManagementClient.Containers.cs</c>.</para>
/// </remarks>
public partial class CosmosManagementClient : ICosmosManagementClient, IDisposable {
    private readonly CosmosClient _cosmosClient;
    private readonly bool _ownsClient;

    /// <summary>Connects with a connection string, or with an account address and the identity of the application.</summary>
    /// <param name="options">The account to manage.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public CosmosManagementClient(CosmosManagementOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal CosmosManagementClient(CosmosManagementOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = CosmosClientOptionsFactory.Create(retry ?? VifaaRetryOptions.Default);
        _cosmosClient = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? new CosmosClient(options.AccountEndpoint!.AbsoluteUri, credential ?? new DefaultAzureCredential(), clientOptions)
            : new CosmosClient(options.ConnectionString, clientOptions);
        _ownsClient = true;
    }

    private CosmosManagementClient(CosmosClient cosmosClient) =>
        _cosmosClient = cosmosClient ?? throw new ArgumentNullException(nameof(cosmosClient));

    /// <summary>Wraps an Azure SDK client that the application configured. It is not disposed by this client.</summary>
    /// <param name="cosmosClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="cosmosClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="cosmosClient"/> is null.</exception>
    public static CosmosManagementClient FromClient(CosmosClient cosmosClient) => new(cosmosClient);

    /// <summary>Disposes the Azure SDK client, when this client created it.</summary>
    public void Dispose() {
        if (_ownsClient) _cosmosClient.Dispose();
        GC.SuppressFinalize(this);
    }

    private Database GetDatabase(string databaseName) {
        Guard.Identifier(databaseName, nameof(databaseName));
        return _cosmosClient.GetDatabase(databaseName);
    }

    private Container GetContainer(string databaseName, string containerName) {
        var database = GetDatabase(databaseName);
        Guard.Identifier(containerName, nameof(containerName));
        return database.GetContainer(containerName);
    }

    private static bool IsNotFound(AzureServiceException error) =>
        error.InnerException is CosmosException { StatusCode: HttpStatusCode.NotFound };

    private static async Task<bool> DeleteIfExistsAsync(Func<Task<ResponseMessage>> request, string failure) {
        try {
            await CosmosRequestExecutor.ExecuteAsync(() => request().EnsureSuccessAsync(), failure).ConfigureAwait(false);
            return true;
        }
        catch (AzureServiceException error) when (IsNotFound(error)) {
            return false;
        }
    }

    private static async Task<bool> ExistsAsync(Func<Task<ResponseMessage>> request, string failure) {
        try {
            await CosmosRequestExecutor.ExecuteAsync(() => request().EnsureSuccessAsync(), failure).ConfigureAwait(false);
            return true;
        }
        catch (AzureServiceException error) when (IsNotFound(error)) {
            return false;
        }
    }

    private static async Task<ThroughputProperties?> ReadThroughputAsync(Func<Task<ThroughputResponse>> request, string failure) {
        try {
            return (await CosmosRequestExecutor.ExecuteAsync(request, failure).ConfigureAwait(false)).Resource;
        }
        // A database that only its containers give throughput to has none of its own.
        catch (AzureServiceException error) when (IsNotFound(error)) {
            return null;
        }
    }

    private static async IAsyncEnumerable<T> ReadAllAsync<T>(Func<FeedIterator<T>> createIterator, string failure,
        [EnumeratorCancellation] CancellationToken cancellationToken) {
        using var iterator = createIterator();
        while (iterator.HasMoreResults) {
            var page = await CosmosRequestExecutor.ExecuteAsync(() => iterator.ReadNextAsync(cancellationToken), failure).ConfigureAwait(false);
            foreach (var item in page) yield return item;
        }
    }
}

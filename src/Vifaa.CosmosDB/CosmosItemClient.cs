using Azure.Core;

namespace Vifaa.CosmosDB;

/// <summary>The <see cref="ICosmosItemClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton.</remarks>
public partial class CosmosItemClient : ICosmosItemClient, IDisposable {
    private readonly CosmosClient _cosmosClient;
    private readonly string _databaseName;
    private readonly bool _ownsClient;

    /// <summary>Connects with a connection string, or with an account endpoint and the identity of the application.</summary>
    /// <param name="options">The account and database to connect to.</param>
    /// <param name="retry">Retry settings for requests Azure throttles. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public CosmosItemClient(CosmosItemOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal CosmosItemClient(CosmosItemOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = CosmosClientOptionsFactory.Create(retry ?? VifaaRetryOptions.Default);
        _cosmosClient = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? new CosmosClient(options.AccountEndpoint!.AbsoluteUri, credential ?? new DefaultAzureCredential(), clientOptions)
            : new CosmosClient(options.ConnectionString, clientOptions);
        _databaseName = options.DatabaseName!;
        _ownsClient = true;
    }

    private CosmosItemClient(CosmosClient cosmosClient, string databaseName) {
        _cosmosClient = cosmosClient ?? throw new ArgumentNullException(nameof(cosmosClient));
        Guard.Identifier(databaseName, nameof(databaseName));
        _databaseName = databaseName;
    }

    /// <summary>Wraps an Azure SDK client that the application configured. It is not disposed by this client.</summary>
    /// <param name="cosmosClient">The configured Azure SDK client. Its serializer is used as it is.</param>
    /// <param name="databaseName">The database that holds the containers.</param>
    /// <returns>A client that sends its requests through <paramref name="cosmosClient"/>.</returns>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public static CosmosItemClient FromClient(CosmosClient cosmosClient, string databaseName) => new(cosmosClient, databaseName);

    /// <summary>Closes the connection, if this client opened it.</summary>
    public void Dispose() {
        if (_ownsClient) _cosmosClient.Dispose();
        GC.SuppressFinalize(this);
    }

    private Container GetContainer(string containerName) {
        Guard.Identifier(containerName, nameof(containerName));
        return _cosmosClient.GetContainer(_databaseName, containerName);
    }
}

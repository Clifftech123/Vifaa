namespace Vifaa.EventHubs;

/// <summary>The <see cref="IEventHubsProcessingClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>
/// It holds connections only while <see cref="ProcessEventsAsync"/> runs, so there is nothing to dispose. One
/// instance processes events once at a time.
/// </remarks>
public partial class EventHubsProcessingClient : IEventHubsProcessingClient {
    private readonly Func<EventProcessorClient> _getProcessorClient;
    private int _processing;

    /// <summary>Connects with connection strings, or with the identity of the application.</summary>
    /// <param name="options">The event hub to read and the blob container for the checkpoints.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public EventHubsProcessingClient(EventHubsProcessingOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal EventHubsProcessingClient(EventHubsProcessingOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        retry ??= VifaaRetryOptions.Default;

        credential ??= new DefaultAzureCredential();
        var containerOptions = new BlobClientOptions();
        containerOptions.ApplyRetry(retry);
        var container = options.CheckpointContainerUri == null
            ? new BlobContainerClient(options.CheckpointConnectionString, options.CheckpointContainerName, containerOptions)
            : new BlobContainerClient(options.CheckpointContainerUri, credential, containerOptions);
        var clientOptions = new EventProcessorClientOptions { RetryOptions = EventHubsRetryOptionsFactory.Create(retry) };

        // The settings are read now, so that changing them later does not affect the next run.
        var (connectionString, fullyQualifiedNamespace, eventHubName, consumerGroup) =
            (options.ConnectionString, options.FullyQualifiedNamespace, options.EventHubName, options.ConsumerGroup);

        // Each run gets its own SDK client, so a run that stopped badly cannot affect the next one.
        _getProcessorClient = () => string.IsNullOrWhiteSpace(connectionString)
            ? new EventProcessorClient(container, consumerGroup, fullyQualifiedNamespace, eventHubName, credential, clientOptions)
            : new EventProcessorClient(container, consumerGroup, connectionString, eventHubName, clientOptions);
    }

    private EventHubsProcessingClient(EventProcessorClient processorClient) {
        if (processorClient == null) throw new ArgumentNullException(nameof(processorClient));
        _getProcessorClient = () => processorClient;
    }

    /// <summary>
    /// Wraps an Azure SDK client that the application configured. Leave its event and error handlers unset. It is
    /// started and stopped by <see cref="ProcessEventsAsync"/>.
    /// </summary>
    /// <param name="processorClient">The configured Azure SDK client.</param>
    /// <returns>A client that reads its events through <paramref name="processorClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="processorClient"/> is null.</exception>
    public static EventHubsProcessingClient FromClient(EventProcessorClient processorClient) => new(processorClient);
}

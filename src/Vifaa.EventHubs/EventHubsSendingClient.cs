namespace Vifaa.EventHubs;

/// <summary>The <see cref="IEventHubsSendingClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>
/// <para>One instance is safe to share between threads, so register it as a singleton.</para>
/// <para>It keeps one connection to the event hub. Disposing it closes a connection it opened itself.</para>
/// </remarks>
public partial class EventHubsSendingClient : IEventHubsSendingClient {
    private readonly EventHubProducerClient _producerClient;
    private readonly bool _ownsClient;
    private int _disposed;

    /// <summary>Connects with a connection string, or with a namespace and the identity of the application.</summary>
    /// <param name="options">The event hub to send to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public EventHubsSendingClient(EventHubsSendingOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal EventHubsSendingClient(EventHubsSendingOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = new EventHubProducerClientOptions {
            RetryOptions = EventHubsRetryOptionsFactory.Create(retry ?? VifaaRetryOptions.Default)
        };
        _producerClient = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? new EventHubProducerClient(options.FullyQualifiedNamespace, options.EventHubName, credential ?? new DefaultAzureCredential(), clientOptions)
            : new EventHubProducerClient(options.ConnectionString, options.EventHubName, clientOptions);
        _ownsClient = true;
    }

    private EventHubsSendingClient(EventHubProducerClient producerClient) =>
        _producerClient = producerClient ?? throw new ArgumentNullException(nameof(producerClient));

    /// <summary>Wraps an Azure SDK client that the application configured. It is not disposed by this client.</summary>
    /// <param name="producerClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its events through <paramref name="producerClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="producerClient"/> is null.</exception>
    public static EventHubsSendingClient FromClient(EventHubProducerClient producerClient) => new(producerClient);

    /// <summary>Closes the connection if this client opened it. The client cannot be used afterwards.</summary>
    public async ValueTask DisposeAsync() {
        if (Interlocked.Exchange(ref _disposed, 1) == 1) return;
        if (_ownsClient) await _producerClient.DisposeAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Closes the connection and waits for that to finish. Prefer <see cref="DisposeAsync"/>.
    /// </summary>
    public void Dispose() => DisposeAsync().AsTask().GetAwaiter().GetResult();

    private void ThrowIfDisposed() {
        if (Volatile.Read(ref _disposed) == 1) throw new ObjectDisposedException(nameof(EventHubsSendingClient));
    }
}

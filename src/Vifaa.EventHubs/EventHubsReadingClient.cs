using System.Runtime.CompilerServices;

namespace Vifaa.EventHubs;

/// <summary>The <see cref="IEventHubsReadingClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton.</remarks>
public class EventHubsReadingClient : IEventHubsReadingClient {
    private readonly EventHubConsumerClient _consumerClient;
    private readonly bool _ownsClient;
    private int _disposed;

    /// <summary>Connects with a connection string, or with the identity of the application.</summary>
    /// <param name="options">The event hub and consumer group.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid.</exception>
    public EventHubsReadingClient(EventHubsReadingOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal EventHubsReadingClient(EventHubsReadingOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = new EventHubConsumerClientOptions {
            RetryOptions = EventHubsRetryOptionsFactory.Create(retry ?? VifaaRetryOptions.Default)
        };
        _consumerClient = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? new EventHubConsumerClient(options.ConsumerGroup, options.FullyQualifiedNamespace, options.EventHubName,
                credential ?? new DefaultAzureCredential(), clientOptions)
            : new EventHubConsumerClient(options.ConsumerGroup, options.ConnectionString, options.EventHubName, clientOptions);
        _ownsClient = true;
    }

    private EventHubsReadingClient(EventHubConsumerClient consumerClient) =>
        _consumerClient = consumerClient ?? throw new ArgumentNullException(nameof(consumerClient));

    /// <summary>Wraps an Azure SDK client that the application configured. The application keeps ownership of it.</summary>
    /// <param name="consumerClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="consumerClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="consumerClient"/> is null.</exception>
    public static EventHubsReadingClient FromClient(EventHubConsumerClient consumerClient) => new(consumerClient);

    /// <inheritdoc/>
    public async Task<EventHubsDetails> GetEventHubDetailsAsync(CancellationToken cancellationToken = default) {
        ThrowIfDisposed();
        var properties = await EventHubsRequestExecutor.ExecuteAsync(
            () => _consumerClient.GetEventHubPropertiesAsync(cancellationToken),
            "Failed to get the properties of the event hub.", cancellationToken).ConfigureAwait(false);
        return EventHubsPropertiesMapper.ToEventHubsDetails(properties);
    }

    /// <inheritdoc/>
    public async Task<EventHubsPartitionDetails> GetPartitionDetailsAsync(string partitionId, CancellationToken cancellationToken = default) {
        Guard.NotBlank(partitionId, nameof(partitionId));
        ThrowIfDisposed();
        var properties = await EventHubsRequestExecutor.ExecuteAsync(
            () => _consumerClient.GetPartitionPropertiesAsync(partitionId, cancellationToken),
            $"Failed to get the properties of partition '{partitionId}'.", cancellationToken).ConfigureAwait(false);
        return EventHubsPropertiesMapper.ToEventHubsPartitionDetails(properties);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<EventHubsReceivedEvent> ReadEventsFromPartitionAsync(string partitionId, EventHubsStartPosition startPosition, CancellationToken cancellationToken = default) {
        Guard.NotBlank(partitionId, nameof(partitionId));
        if (startPosition == null) throw new ArgumentNullException(nameof(startPosition));
        ThrowIfDisposed();
        return ReadAsync(_consumerClient.ReadEventsFromPartitionAsync(partitionId, startPosition.Position, cancellationToken),
            $"Failed to read partition '{partitionId}'.", cancellationToken);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<EventHubsReceivedEvent> ReadEventsAsync(bool startReadingAtEarliestEvent = false, CancellationToken cancellationToken = default) {
        ThrowIfDisposed();
        return ReadAsync(_consumerClient.ReadEventsAsync(startReadingAtEarliestEvent, null, cancellationToken),
            "Failed to read the event hub.", cancellationToken);
    }

    // Reads the SDK's stream one event at a time, so a failure on any read surfaces as an AzureServiceException.
    private static async IAsyncEnumerable<EventHubsReceivedEvent> ReadAsync(IAsyncEnumerable<PartitionEvent> events, string failureMessage,
        [EnumeratorCancellation] CancellationToken cancellationToken) {
        var enumerator = events.GetAsyncEnumerator(cancellationToken);
        try {
            while (await EventHubsRequestExecutor.ExecuteAsync(() => enumerator.MoveNextAsync().AsTask(), failureMessage, cancellationToken).ConfigureAwait(false)) {
                var partitionEvent = enumerator.Current;
                // Without a wait time the SDK never yields an empty event, but check rather than trust it.
                if (partitionEvent.Data == null) continue;
                yield return new EventHubsReceivedEvent(partitionEvent.Data, partitionEvent.Partition.PartitionId, static _ =>
                    throw new InvalidOperationException("Events read with IEventHubsReadingClient have no checkpoints. Use IEventHubsProcessingClient to save progress."));
            }
        }
        finally {
            await enumerator.DisposeAsync().ConfigureAwait(false);
        }
    }

    /// <summary>Closes the connection, if this client opened it.</summary>
    /// <returns>A <see cref="ValueTask"/> that completes when the connection is closed.</returns>
    public async ValueTask DisposeAsync() {
        if (Interlocked.Exchange(ref _disposed, 1) == 1) return;
        if (_ownsClient) await _consumerClient.DisposeAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }

    /// <summary>Closes the connection, if this client opened it.</summary>
    public void Dispose() => DisposeAsync().AsTask().GetAwaiter().GetResult();

    private void ThrowIfDisposed() {
        if (Volatile.Read(ref _disposed) == 1) throw new ObjectDisposedException(nameof(EventHubsReadingClient));
    }
}

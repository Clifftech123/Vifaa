using Azure.Core;

namespace Vifaa.ServiceBus;

/// <summary>The <see cref="IServiceBusMessagingClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>
/// <para>One instance is safe to share between threads, so register it as a singleton.</para>
/// <para>It keeps one connection to each queue, topic and subscription it uses. Disposing it closes them.</para>
/// </remarks>
public partial class ServiceBusMessagingClient : IServiceBusMessagingClient {
    private readonly ServiceBusClient _serviceBusClient;
    private readonly bool _ownsClient;
    private readonly Dictionary<string, ServiceBusSender> _senders = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, ServiceBusReceiver> _receivers = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _gate = new();
    private bool _disposed;

    /// <summary>Connects with a connection string, or with a namespace and the identity of the application.</summary>
    /// <param name="options">The namespace to connect to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public ServiceBusMessagingClient(ServiceBusMessagingOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal ServiceBusMessagingClient(ServiceBusMessagingOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = ServiceBusClientOptionsFactory.Create(retry ?? VifaaRetryOptions.Default);
        _serviceBusClient = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? new ServiceBusClient(options.FullyQualifiedNamespace, credential ?? new DefaultAzureCredential(), clientOptions)
            : new ServiceBusClient(options.ConnectionString, clientOptions);
        _ownsClient = true;
    }

    private ServiceBusMessagingClient(ServiceBusClient serviceBusClient) =>
        _serviceBusClient = serviceBusClient ?? throw new ArgumentNullException(nameof(serviceBusClient));

    /// <summary>Wraps an Azure SDK client that the application configured. It is not disposed by this client.</summary>
    /// <param name="serviceBusClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="serviceBusClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="serviceBusClient"/> is null.</exception>
    public static ServiceBusMessagingClient FromClient(ServiceBusClient serviceBusClient) => new(serviceBusClient);

    /// <summary>Closes the connections this client opened. It cannot be used afterwards.</summary>
    public async ValueTask DisposeAsync() {
        List<IAsyncDisposable> connections;
        lock (_gate) {
            if (_disposed) return;
            _disposed = true;
            connections = _senders.Values.Cast<IAsyncDisposable>().Concat(_receivers.Values).ToList();
            _senders.Clear();
            _receivers.Clear();
        }

        foreach (var connection in connections) await connection.DisposeAsync().ConfigureAwait(false);
        if (_ownsClient) await _serviceBusClient.DisposeAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Closes the connections and waits for that to finish. Prefer <see cref="DisposeAsync"/>.
    /// </summary>
    public void Dispose() => DisposeAsync().AsTask().GetAwaiter().GetResult();

    private ServiceBusSender GetSender(string queueOrTopicName) {
        Guard.NotBlank(queueOrTopicName, nameof(queueOrTopicName));
        return GetOrCreate(_senders, queueOrTopicName, () => _serviceBusClient.CreateSender(queueOrTopicName));
    }

    private ServiceBusReceiver GetQueueReceiver(string queueName) {
        Guard.NotBlank(queueName, nameof(queueName));
        return GetOrCreate(_receivers, queueName, () => _serviceBusClient.CreateReceiver(queueName));
    }

    private ServiceBusReceiver GetSubscriptionReceiver(string topicName, string subscriptionName) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return GetOrCreate(_receivers, $"{topicName}/Subscriptions/{subscriptionName}",
            () => _serviceBusClient.CreateReceiver(topicName, subscriptionName));
    }

    private ServiceBusReceiver GetDeadLetterReceiver(string queueName) {
        Guard.NotBlank(queueName, nameof(queueName));
        return GetOrCreate(_receivers, $"{queueName}/$DeadLetterQueue",
            () => _serviceBusClient.CreateReceiver(queueName, new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter }));
    }

    private ServiceBusReceiver GetSubscriptionDeadLetterReceiver(string topicName, string subscriptionName) {
        Guard.NotBlank(topicName, nameof(topicName));
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return GetOrCreate(_receivers, $"{topicName}/Subscriptions/{subscriptionName}/$DeadLetterQueue",
            () => _serviceBusClient.CreateReceiver(topicName, subscriptionName, new ServiceBusReceiverOptions { SubQueue = SubQueue.DeadLetter }));
    }

    private void ThrowIfDisposed() {
        lock (_gate)
            if (_disposed) throw new ObjectDisposedException(nameof(ServiceBusMessagingClient));
    }

    // Creating a sender or receiver does no network work, so a lock is enough. A failure is not kept.
    private T GetOrCreate<T>(Dictionary<string, T> connections, string key, Func<T> create) {
        lock (_gate) {
            if (_disposed) throw new ObjectDisposedException(nameof(ServiceBusMessagingClient));
            if (!connections.TryGetValue(key, out var connection))
                connections[key] = connection = create();
            return connection;
        }
    }
}

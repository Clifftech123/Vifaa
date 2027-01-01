using System.Collections.Concurrent;
using Azure.Core;
using Azure.Identity;
using Azure.Messaging.EventGrid.Namespaces;

namespace Vifaa.EventGrid;

/// <summary>The <see cref="IEventGridNamespaceClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>One instance is safe to share between threads, so register it as a singleton.</remarks>
public partial class EventGridNamespaceClient : IEventGridNamespaceClient {
    // Azure takes at most this many events, or lock tokens, in one request.
    private const int MaxEventsPerRequest = 1000;
    private const int MaxReceiveEvents = 100;
    private static readonly TimeSpan s_minWait = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan s_maxWait = TimeSpan.FromSeconds(120);

    private readonly EventGridSenderClient _sender;
    private readonly Func<string, EventGridReceiverClient> _createReceiver;
    private readonly ConcurrentDictionary<string, EventGridReceiverClient> _receivers = new(StringComparer.Ordinal);

    /// <summary>Connects to a namespace topic with an access key, or with the identity of the application.</summary>
    /// <param name="options">The namespace and topic.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">A setting is missing or not valid.</exception>
    public EventGridNamespaceClient(EventGridNamespaceOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    internal EventGridNamespaceClient(EventGridNamespaceOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var effective = retry ?? VifaaRetryOptions.Default;
        var senderOptions = new EventGridSenderClientOptions();
        senderOptions.ApplyRetry(effective.Enabled ? effective.WithinSdkLimits() : effective);
        var receiverOptions = new EventGridReceiverClientOptions();
        receiverOptions.ApplyRetry(effective.Enabled ? effective.WithinSdkLimits() : effective);
        var endpoint = options.Endpoint!;
        var topic = options.TopicName!;
        if (options.AccessKey != null) {
            var key = new AzureKeyCredential(options.AccessKey);
            _sender = new EventGridSenderClient(endpoint, topic, key, senderOptions);
            _createReceiver = subscription => new EventGridReceiverClient(endpoint, topic, subscription, key, receiverOptions);
        }
        else {
            var token = credential ?? new DefaultAzureCredential();
            _sender = new EventGridSenderClient(endpoint, topic, token, senderOptions);
            _createReceiver = subscription => new EventGridReceiverClient(endpoint, topic, subscription, token, receiverOptions);
        }
    }

    private EventGridNamespaceClient(EventGridSenderClient sender, Func<string, EventGridReceiverClient> createReceiver) {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
        _createReceiver = createReceiver ?? throw new ArgumentNullException(nameof(createReceiver));
    }

    /// <summary>Wraps Azure SDK clients that the application configured.</summary>
    /// <param name="sender">The configured sender, for the topic.</param>
    /// <param name="createReceiver">Creates a configured receiver for a subscription name.</param>
    /// <returns>A client that sends its requests through the given clients.</returns>
    /// <exception cref="ArgumentNullException">An argument is null.</exception>
    public static EventGridNamespaceClient FromClients(EventGridSenderClient sender, Func<string, EventGridReceiverClient> createReceiver) =>
        new(sender, createReceiver);

    /// <inheritdoc/>
    public Task SendEventAsync(EventGridOutgoingEvent outgoingEvent, CancellationToken cancellationToken = default) {
        if (outgoingEvent == null) throw new ArgumentNullException(nameof(outgoingEvent));
        var cloudEvent = CloudEventMapper.ToCloudEvent(outgoingEvent);
        return EventGridRequestExecutor.ExecuteAsync(() => _sender.SendAsync(cloudEvent, cancellationToken),
            "Failed to send an event to the namespace topic.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task SendEventsAsync(IEnumerable<EventGridOutgoingEvent> outgoingEvents, CancellationToken cancellationToken = default) {
        if (outgoingEvents == null) throw new ArgumentNullException(nameof(outgoingEvents));
        var cloudEvents = new List<CloudEvent>();
        foreach (var outgoingEvent in outgoingEvents) {
            if (outgoingEvent == null) throw new ArgumentException("An event is null.", nameof(outgoingEvents));
            if (cloudEvents.Count == MaxEventsPerRequest)
                throw new ArgumentException($"Send at most {MaxEventsPerRequest} events at a time.", nameof(outgoingEvents));
            cloudEvents.Add(CloudEventMapper.ToCloudEvent(outgoingEvent));
        }
        return EventGridRequestExecutor.ExecuteAsync(
            () => cloudEvents.Count == 0 ? Task.CompletedTask : _sender.SendAsync(cloudEvents, cancellationToken),
            "Failed to send events to the namespace topic.", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<EventGridReceivedEvent>> ReceiveEventsAsync(string subscriptionName, int maxEvents = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default) {
        var receiver = GetReceiver(subscriptionName);
        if (maxEvents is < 1 or > MaxReceiveEvents)
            throw new ArgumentOutOfRangeException(nameof(maxEvents), maxEvents, $"Receive 1 to {MaxReceiveEvents} events at a time.");
        if (maxWaitTime is { } wait && (wait < s_minWait || wait > s_maxWait))
            throw new ArgumentOutOfRangeException(nameof(maxWaitTime), wait, "Wait 10 to 120 seconds.");
        var result = await EventGridRequestExecutor.ExecuteAsync(
            () => receiver.ReceiveAsync(maxEvents, maxWaitTime, cancellationToken),
            $"Failed to receive events from subscription '{subscriptionName}'.", cancellationToken).ConfigureAwait(false);
        return result.Value.Details.Select(static detail => new EventGridReceivedEvent {
            Id = detail.Event.Id,
            Source = detail.Event.Source,
            Type = detail.Event.Type,
            Subject = detail.Event.Subject,
            Time = detail.Event.Time,
            DataContentType = detail.Event.DataContentType,
            Data = detail.Event.Data?.ToArray() ?? [],
            LockToken = detail.BrokerProperties.LockToken,
            DeliveryCount = detail.BrokerProperties.DeliveryCount
        }).ToList();
    }

    /// <inheritdoc/>
    public async Task<EventGridSettlementResult> AcknowledgeEventsAsync(string subscriptionName, IEnumerable<string> lockTokens, CancellationToken cancellationToken = default) {
        var receiver = GetReceiver(subscriptionName);
        var tokens = RequireTokens(lockTokens);
        var result = await EventGridRequestExecutor.ExecuteAsync(() => receiver.AcknowledgeAsync(tokens, cancellationToken),
            $"Failed to acknowledge events of subscription '{subscriptionName}'.", cancellationToken).ConfigureAwait(false);
        return ToResult(result.Value.SucceededLockTokens, result.Value.FailedLockTokens);
    }

    /// <inheritdoc/>
    public async Task<EventGridSettlementResult> ReleaseEventsAsync(string subscriptionName, IEnumerable<string> lockTokens, EventGridReleaseDelay delay = EventGridReleaseDelay.None, CancellationToken cancellationToken = default) {
        var receiver = GetReceiver(subscriptionName);
        var tokens = RequireTokens(lockTokens);
        var releaseDelay = delay switch {
            EventGridReleaseDelay.None => ReleaseDelay.NoDelay,
            EventGridReleaseDelay.TenSeconds => ReleaseDelay.TenSeconds,
            EventGridReleaseDelay.OneMinute => ReleaseDelay.OneMinute,
            EventGridReleaseDelay.TenMinutes => ReleaseDelay.TenMinutes,
            EventGridReleaseDelay.OneHour => ReleaseDelay.OneHour,
            _ => throw new ArgumentOutOfRangeException(nameof(delay), delay, "Use one of the EventGridReleaseDelay values.")
        };
        var result = await EventGridRequestExecutor.ExecuteAsync(() => receiver.ReleaseAsync(tokens, releaseDelay, cancellationToken),
            $"Failed to release events of subscription '{subscriptionName}'.", cancellationToken).ConfigureAwait(false);
        return ToResult(result.Value.SucceededLockTokens, result.Value.FailedLockTokens);
    }

    /// <inheritdoc/>
    public async Task<EventGridSettlementResult> RejectEventsAsync(string subscriptionName, IEnumerable<string> lockTokens, CancellationToken cancellationToken = default) {
        var receiver = GetReceiver(subscriptionName);
        var tokens = RequireTokens(lockTokens);
        var result = await EventGridRequestExecutor.ExecuteAsync(() => receiver.RejectAsync(tokens, cancellationToken),
            $"Failed to reject events of subscription '{subscriptionName}'.", cancellationToken).ConfigureAwait(false);
        return ToResult(result.Value.SucceededLockTokens, result.Value.FailedLockTokens);
    }

    /// <inheritdoc/>
    public async Task<EventGridSettlementResult> RenewEventLocksAsync(string subscriptionName, IEnumerable<string> lockTokens, CancellationToken cancellationToken = default) {
        var receiver = GetReceiver(subscriptionName);
        var tokens = RequireTokens(lockTokens);
        var result = await EventGridRequestExecutor.ExecuteAsync(() => receiver.RenewLocksAsync(tokens, cancellationToken),
            $"Failed to renew the locks of events of subscription '{subscriptionName}'.", cancellationToken).ConfigureAwait(false);
        return ToResult(result.Value.SucceededLockTokens, result.Value.FailedLockTokens);
    }

    private EventGridReceiverClient GetReceiver(string subscriptionName) {
        Guard.NotBlank(subscriptionName, nameof(subscriptionName));
        return _receivers.GetOrAdd(subscriptionName, _createReceiver);
    }

    private static List<string> RequireTokens(IEnumerable<string> lockTokens) {
        if (lockTokens == null) throw new ArgumentNullException(nameof(lockTokens));
        var tokens = lockTokens.ToList();
        if (tokens.Count is 0 or > MaxEventsPerRequest)
            throw new ArgumentException($"Give 1 to {MaxEventsPerRequest} lock tokens.", nameof(lockTokens));
        if (tokens.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("A lock token is empty.", nameof(lockTokens));
        return tokens;
    }

    private static EventGridSettlementResult ToResult(IEnumerable<string> succeeded, IEnumerable<FailedLockToken> failed) => new() {
        SucceededLockTokens = succeeded.ToList(),
        FailedLockTokens = failed.Select(static token => (token.LockToken, (string?)token.Error?.Code, (string?)token.Error?.Message)).ToList()
    };
}

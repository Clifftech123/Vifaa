namespace Vifaa.ServiceBus.Models;

/// <summary>
/// A session of a queue or subscription, locked for you, so that you receive its messages in order. Dispose it to
/// let others take the session.
/// </summary>
public class ServiceBusSession : IAsyncDisposable {
    private readonly ServiceBusSessionReceiver _receiver;
    private readonly ReceiverSettler _settler;

    internal ServiceBusSession(ServiceBusSessionReceiver receiver) {
        _receiver = receiver;
        _settler = new ReceiverSettler(receiver);
    }

    /// <summary>The ID of the session.</summary>
    public string SessionId => _receiver.SessionId;

    /// <summary>When the lock on the session ends. Renew it before then with <see cref="RenewLockAsync"/>.</summary>
    public DateTimeOffset LockedUntil => _receiver.SessionLockedUntil;

    /// <summary>
    /// The <see cref="ReceiveMessagesAsync"/> operation receives the next messages of the session, in order. Settle
    /// each one with <see cref="IServiceBusMessagingClient.CompleteMessageAsync"/> or another settle operation.
    /// </summary>
    /// <param name="maxMessages">The most messages to return. The default is 1.</param>
    /// <param name="maxWaitTime">Optional. How long to wait for a first message. The Azure SDK default is used when this is <c>null</c>.</param>
    /// <param name="cancellationToken">Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.</param>
    /// <returns>An <see cref="IReadOnlyList{T}"/> of <see cref="ServiceBusDelivery"/>, empty when none arrived in time.</returns>
    /// <remarks>An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the service.</remarks>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxMessages"/> is less than 1.</exception>
    public async Task<IReadOnlyList<ServiceBusDelivery>> ReceiveMessagesAsync(int maxMessages = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default) {
        if (maxMessages < 1) throw new ArgumentOutOfRangeException(nameof(maxMessages), "Ask for at least one message.");
        var messages = await ServiceBusRequestExecutor.ExecuteAsync(
            () => _receiver.ReceiveMessagesAsync(maxMessages, maxWaitTime, cancellationToken),
            $"Failed to receive messages of session '{SessionId}'.").ConfigureAwait(false);
        return messages.Select(message => new ServiceBusDelivery(message, _settler)).ToList();
    }

    /// <summary>The <see cref="GetStateAsync"/> operation returns the state that the application stored with the session.</summary>
    /// <param name="cancellationToken">Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.</param>
    /// <returns>A <see cref="BinaryData"/> with the state, or <c>null</c> when none was stored.</returns>
    /// <remarks>An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the service.</remarks>
    public Task<BinaryData?> GetStateAsync(CancellationToken cancellationToken = default) =>
        ServiceBusRequestExecutor.ExecuteAsync<BinaryData?>(
            async () => await _receiver.GetSessionStateAsync(cancellationToken).ConfigureAwait(false),
            $"Failed to get the state of session '{SessionId}'.");

    /// <summary>
    /// The <see cref="SetStateAsync"/> operation stores state with the session, such as how far a workflow got, for
    /// whoever takes the session next.
    /// </summary>
    /// <param name="state">The state, or <c>null</c> to remove it.</param>
    /// <param name="cancellationToken">Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.</param>
    /// <remarks>An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the service.</remarks>
    public Task SetStateAsync(BinaryData? state, CancellationToken cancellationToken = default) =>
        ServiceBusRequestExecutor.ExecuteAsync(
            () => _receiver.SetSessionStateAsync(state, cancellationToken),
            $"Failed to set the state of session '{SessionId}'.");

    /// <summary>The <see cref="RenewLockAsync"/> operation extends the lock on the session, and so on its messages.</summary>
    /// <param name="cancellationToken">Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.</param>
    /// <remarks>An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the service.</remarks>
    public Task RenewLockAsync(CancellationToken cancellationToken = default) =>
        ServiceBusRequestExecutor.ExecuteAsync(
            () => _receiver.RenewSessionLockAsync(cancellationToken),
            $"Failed to renew the lock of session '{SessionId}'.");

    /// <summary>Releases the session, so that another receiver can take it.</summary>
    /// <returns>A <see cref="ValueTask"/> that completes when the session is released.</returns>
    public async ValueTask DisposeAsync() {
        await _receiver.DisposeAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }
}

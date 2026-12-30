namespace Vifaa.EventHubs;

public partial class EventHubsProcessingClient {
    /// <summary>
    /// The <see cref="ProcessEventsAsync"/> operation reads events and passes each one to
    /// <paramref name="eventHandler"/>, until <paramref name="cancellationToken"/> is cancelled or a handler
    /// fails. Each partition starts after its last checkpoint, or at its oldest event when it has none.
    /// </summary>
    /// <param name="eventHandler">
    /// Handles one event. Call <see cref="EventHubsReceivedEvent.CheckpointAsync"/> after the work is done. It is
    /// called for one event at a time within a partition, in order, and for several partitions at once. Its token
    /// is cancelled when processing stops or another consumer takes over the partition.
    /// </param>
    /// <param name="errorHandler">
    /// Is told about failures that reading recovers from by itself, such as a lost connection. Log them here. It
    /// can be called several times at once. Throw from it to stop processing.
    /// </param>
    /// <param name="cancellationToken">
    /// Cancel this <see cref="CancellationToken"/> to stop. The operation then waits for the handlers that are
    /// still running, gives up its partitions, and completes without an exception.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that runs for as long as events are processed.
    /// </returns>
    /// <remarks>
    /// <para>
    /// An exception from <paramref name="eventHandler"/> stops processing on every partition and is thrown to you
    /// unchanged. No later event is handled, so an unhandled event is not skipped: it is read again on the next
    /// run. Catch exceptions inside the handler to carry on instead. If handlers of other partitions fail while
    /// processing stops, those exceptions go to <paramref name="errorHandler"/>.
    /// </para>
    /// <para>
    /// Events are delivered at least once. After a restart, or when partitions move between consumers, the events
    /// since the last checkpoint are handled again, so handling an event twice must be safe.
    /// </para>
    /// <para>
    /// Consumers with the same event hub, consumer group and checkpoint container share the partitions between
    /// them. The container must already exist.
    /// </para>
    /// <para>
    /// An <see cref="AzureServiceException"/> will be thrown if processing cannot start, or stops on a failure it
    /// cannot recover from. It carries the error code of the service, such as <c>ContainerNotFound</c>.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// A handler is <c>null</c>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// This client is already processing events, or the Azure SDK client it wraps has handlers of its own.
    /// </exception>
    public async Task ProcessEventsAsync(Func<EventHubsReceivedEvent, CancellationToken, Task> eventHandler, Func<EventHubsProcessingError, Task> errorHandler, CancellationToken cancellationToken = default) {
        if (eventHandler == null) throw new ArgumentNullException(nameof(eventHandler));
        if (errorHandler == null) throw new ArgumentNullException(nameof(errorHandler));
        if (Interlocked.Exchange(ref _processing, 1) == 1)
            throw new InvalidOperationException("This client is already processing events. Stop that first, or use another client.");

        try {
            var run = new EventHubsProcessingRun(_getProcessorClient(), eventHandler, errorHandler, cancellationToken);
            await run.RunAsync().ConfigureAwait(false);
        }
        finally {
            Volatile.Write(ref _processing, 0);
        }
    }
}

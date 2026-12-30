namespace Vifaa.EventHubs;

/// <summary>
/// Reads the events of an event hub in Azure Event Hubs, and keeps checkpoints in a blob container so that a
/// restarted application continues where it stopped.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddEventHubsProcessing(...)</c> and inject this interface.</para>
/// <para>One registration works with one event hub and consumer group. To send events, use <see cref="IEventHubsSendingClient"/>.</para>
/// <para>There is an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/eventhubs.md">the Vifaa Event Hubs guide</see>.</para>
/// </remarks>
public interface IEventHubsProcessingClient {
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
    Task ProcessEventsAsync(Func<EventHubsReceivedEvent, CancellationToken, Task> eventHandler, Func<EventHubsProcessingError, Task> errorHandler, CancellationToken cancellationToken = default);
}

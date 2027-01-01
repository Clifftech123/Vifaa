namespace Vifaa.EventHubs;

/// <summary>Sends events to an event hub in Azure Event Hubs.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddEventHubsSending(...)</c> and inject this interface.</para>
/// <para>One registration works with one event hub. To read events, use <see cref="IEventHubsProcessingClient"/>.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/eventhubs.md">the Vifaa Event Hubs guide</see>.</para>
/// </remarks>
public interface IEventHubsSendingClient : IAsyncDisposable, IDisposable {
    /// <summary>
    /// The <see cref="SendEventAsync"/> operation sends one event to the event hub.
    /// </summary>
    /// <param name="outgoingEvent">
    /// The event to send.
    /// </param>
    /// <param name="partitionKey">
    /// Optional. Events sent with the same key go to the same partition, so they are read in the order they were
    /// sent. Event Hubs spreads the events over the partitions when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when Event Hubs has accepted the event.
    /// </returns>
    /// <remarks>
    /// <para>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service, which is <c>MessageSizeExceeded</c> when the event is larger than the event hub accepts.
    /// </para>
    /// <para>
    /// After a failure such as a timeout the event may still have been accepted, so sending it again can make a
    /// duplicate.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The partition key is empty, or the event has no body or a property of a type that cannot be sent.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="outgoingEvent"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task SendEventAsync(EventHubsOutgoingEvent outgoingEvent, string? partitionKey = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendEventsAsync"/> operation sends several events in as few requests as their size allows,
    /// in the order given. Nothing is sent when one of the events is too large.
    /// </summary>
    /// <param name="outgoingEvents">
    /// The events to send. Nothing happens when there are none.
    /// </param>
    /// <param name="partitionKey">
    /// Optional. Events sent with the same key go to the same partition, so they are read in the order they were
    /// sent. Event Hubs spreads the events over the partitions when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when Event Hubs has accepted all of the events.
    /// </returns>
    /// <remarks>
    /// <para>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service, which is <c>MessageSizeExceeded</c> when one event is larger than the event hub accepts.
    /// </para>
    /// <para>
    /// Events that fit in one request are accepted together or not at all. When they need several requests and a
    /// later one fails, the earlier events stay in the event hub, and the message of the exception says how many.
    /// Cancelling between two requests also leaves the earlier events there. Sending everything again makes
    /// duplicates, which readers of an event hub must be able to handle.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// The partition key is empty, or an event is <c>null</c>, has no body or has a property of a type that cannot
    /// be sent.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="outgoingEvents"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client was disposed.
    /// </exception>
    Task SendEventsAsync(IEnumerable<EventHubsOutgoingEvent> outgoingEvents, string? partitionKey = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendEventsToPartitionAsync"/> operation sends events to one partition, chosen by id. Large
    /// lists are split into batches as needed.
    /// </summary>
    /// <param name="partitionId">
    /// The id of the partition, such as <c>0</c>. <see cref="GetEventHubDetailsAsync"/> lists them.
    /// </param>
    /// <param name="outgoingEvents">
    /// The events. An empty list sends nothing.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// Prefer a partition key: sending to a partition by id fails while that partition is unavailable, where a key
    /// would not. An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error
    /// code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    Task SendEventsToPartitionAsync(string partitionId, IEnumerable<EventHubsOutgoingEvent> outgoingEvents, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetEventHubDetailsAsync"/> operation returns the name of the event hub, when it was created,
    /// and the ids of its partitions.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="EventHubsDetails"/> describing the event hub.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    Task<EventHubsDetails> GetEventHubDetailsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="GetPartitionDetailsAsync"/> operation returns the state of one partition: whether it is
    /// empty, and its oldest and newest events.
    /// </summary>
    /// <param name="partitionId">
    /// The id of the partition, such as <c>0</c>. <see cref="GetEventHubDetailsAsync"/> lists them.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="EventHubsPartitionDetails"/> describing the partition.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The client has been disposed.
    /// </exception>
    Task<EventHubsPartitionDetails> GetPartitionDetailsAsync(string partitionId, CancellationToken cancellationToken = default);
}

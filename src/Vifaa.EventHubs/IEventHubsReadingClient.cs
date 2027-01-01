namespace Vifaa.EventHubs;

/// <summary>
/// Reads events straight from the partitions of an event hub, and returns the properties of the hub and its partitions.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddEventHubsReading(options => ...)</c> and inject this interface.</para>
/// <para>
/// It saves no checkpoints and does not share partitions between instances: it suits tools, tests and small
/// readers. For production processing, use <see cref="IEventHubsProcessingClient"/>.
/// </para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/eventhubs.md">the Vifaa Event Hubs guide</see>.</para>
/// </remarks>
public interface IEventHubsReadingClient : IAsyncDisposable, IDisposable {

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

    /// <summary>
    /// The <see cref="ReadEventsFromPartitionAsync"/> operation reads the events of one partition, from a start
    /// position, as they arrive. The stream ends only when <paramref name="cancellationToken"/> is cancelled.
    /// </summary>
    /// <param name="partitionId">
    /// The id of the partition, such as <c>0</c>. <see cref="GetEventHubDetailsAsync"/> lists them.
    /// </param>
    /// <param name="startPosition">
    /// Where to start, such as <see cref="EventHubsStartPosition.Earliest"/> or
    /// <see cref="EventHubsStartPosition.FromSequenceNumber"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="EventHubsReceivedEvent"/>. The events have no
    /// checkpoints.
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
    IAsyncEnumerable<EventHubsReceivedEvent> ReadEventsFromPartitionAsync(string partitionId, EventHubsStartPosition startPosition, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReadEventsAsync"/> operation reads the events of every partition as they arrive. The stream
    /// ends only when <paramref name="cancellationToken"/> is cancelled.
    /// </summary>
    /// <param name="startReadingAtEarliestEvent">
    /// Optional. <c>true</c> to start from the oldest events; <c>false</c>, the default, to read only new ones.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="EventHubsReceivedEvent"/>. The events have no
    /// checkpoints.
    /// </returns>
    /// <remarks>
    /// Microsoft meant this for trying things out, not for production: it reads every partition in one client. An
    /// <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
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
    IAsyncEnumerable<EventHubsReceivedEvent> ReadEventsAsync(bool startReadingAtEarliestEvent = false, CancellationToken cancellationToken = default);
}

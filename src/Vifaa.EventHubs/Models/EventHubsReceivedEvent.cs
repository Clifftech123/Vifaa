using System.Collections.ObjectModel;

namespace Vifaa.EventHubs.Models;

/// <summary>An event read from a partition. Checkpoint it after handling it.</summary>
public class EventHubsReceivedEvent {
    private readonly EventData _eventData;
    private readonly Func<CancellationToken, Task> _checkpoint;

    internal EventHubsReceivedEvent(EventData eventData, string partitionId, Func<CancellationToken, Task> checkpoint) {
        _eventData = eventData;
        _checkpoint = checkpoint;
        PartitionId = partitionId;
        Properties = new ReadOnlyDictionary<string, object>(eventData.Properties);
    }

    /// <summary>
    /// The <see cref="Create"/> operation makes an event for a test of code that handles events. It was not read
    /// from Azure.
    /// </summary>
    /// <param name="body">The content of the event.</param>
    /// <param name="partitionId">The partition the event was read from.</param>
    /// <param name="sequenceNumber">The position of the event in its partition.</param>
    /// <param name="partitionKey">Optional. The key the event was sent with.</param>
    /// <param name="properties">Optional. The sender's name and value pairs.</param>
    /// <param name="checkpoint">
    /// Optional. Called by <see cref="CheckpointAsync"/>, which does nothing when this is not set.
    /// </param>
    /// <returns>An <see cref="EventHubsReceivedEvent"/> with these values.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="body"/> or <paramref name="partitionId"/> is <c>null</c>.
    /// </exception>
    public static EventHubsReceivedEvent Create(BinaryData body, string partitionId = "0", long sequenceNumber = 0,
        string? partitionKey = null, IDictionary<string, object>? properties = null, Func<CancellationToken, Task>? checkpoint = null) {
        if (body == null) throw new ArgumentNullException(nameof(body));
        if (partitionId == null) throw new ArgumentNullException(nameof(partitionId));
        var eventData = EventHubsModelFactory.EventData(body, properties, partitionKey: partitionKey,
            sequenceNumber: sequenceNumber, offsetString: null);
        return new EventHubsReceivedEvent(eventData, partitionId, checkpoint ?? (_ => Task.CompletedTask));
    }

    /// <summary>The content. Use <c>Body.ToString()</c> for text.</summary>
    public BinaryData Body => _eventData.EventBody;

    /// <summary>The partition the event was read from.</summary>
    public string PartitionId { get; }

    /// <summary>The key the event was sent with, when it had one.</summary>
    public string? PartitionKey => _eventData.PartitionKey;

    /// <summary>The position of the event in its partition. It grows with each event.</summary>
    public long SequenceNumber => _eventData.SequenceNumber;

    /// <summary>The place of the event in its partition, as Event Hubs records it. Do not calculate with it.</summary>
    public string? Offset => _eventData.OffsetString;

    /// <summary>When Event Hubs accepted the event.</summary>
    public DateTimeOffset EnqueuedOn => _eventData.EnqueuedTime;

    /// <summary>The identifier given by the sender.</summary>
    public string? MessageId => _eventData.MessageId;

    /// <summary>The type of the content.</summary>
    public string? ContentType => _eventData.ContentType;

    /// <summary>The identifier that ties this event to another one.</summary>
    public string? CorrelationId => _eventData.CorrelationId;

    /// <summary>The sender's own name and value pairs.</summary>
    public IReadOnlyDictionary<string, object> Properties { get; }

    /// <summary>
    /// The <see cref="CheckpointAsync"/> operation records that this event, and every earlier one in its partition,
    /// has been handled. The next run continues after it.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled. Leave it out to record an event you have just handled while processing is stopping.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the checkpoint is stored.
    /// </returns>
    /// <remarks>
    /// <para>
    /// Each call writes to Blob Storage, which takes time and is billed. With many events, checkpoint once every
    /// so many. The events since the last checkpoint are handled again after a restart.
    /// </para>
    /// <para>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of
    /// the service.
    /// </para>
    /// </remarks>
    public Task CheckpointAsync(CancellationToken cancellationToken = default) => _checkpoint(cancellationToken);
}

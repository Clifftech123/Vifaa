using System.Runtime.Serialization;

namespace Vifaa.EventHubs;

public partial class EventHubsSendingClient {
    // The name of the event hub is in the inner exception.
    private const string FailureMessage = "Failed to send events to the event hub.";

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
    public async Task SendEventAsync(EventHubsOutgoingEvent outgoingEvent, string? partitionKey = null, CancellationToken cancellationToken = default) {
        if (outgoingEvent == null) throw new ArgumentNullException(nameof(outgoingEvent));
        await SendAsync(new[] { EventDataMapper.ToEventData(outgoingEvent, nameof(outgoingEvent)) }, partitionKey,
            nameof(outgoingEvent), cancellationToken).ConfigureAwait(false);
    }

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
    public async Task SendEventsAsync(IEnumerable<EventHubsOutgoingEvent> outgoingEvents, string? partitionKey = null, CancellationToken cancellationToken = default) {
        if (outgoingEvents == null) throw new ArgumentNullException(nameof(outgoingEvents));
        var events = outgoingEvents
            .Select(outgoingEvent => EventDataMapper.ToEventData(
                outgoingEvent ?? throw new ArgumentException("An event is null.", nameof(outgoingEvents)), nameof(outgoingEvents)))
            .ToList();
        await SendAsync(events, partitionKey, nameof(outgoingEvents), cancellationToken).ConfigureAwait(false);
    }

    private Task SendAsync(IReadOnlyList<EventData> events, string? partitionKey, string parameterName, CancellationToken cancellationToken) {
        if (partitionKey != null) Guard.NotBlank(partitionKey, nameof(partitionKey));
        return SendAsync(events, new CreateBatchOptions { PartitionKey = partitionKey }, parameterName, cancellationToken);
    }

    // A batch goes to one partition key, to one partition, or wherever the service puts it.
    private async Task SendAsync(IReadOnlyList<EventData> events, CreateBatchOptions batchOptions, string parameterName, CancellationToken cancellationToken) {
        ThrowIfDisposed();
        if (events.Count == 0) return;

        var batches = new List<(EventDataBatch Batch, int Count)>();
        try {
            // Every batch is filled before the first is sent, so an event that is too large stops all of them.
            await FillBatchesAsync(batches, events, batchOptions, parameterName, cancellationToken).ConfigureAwait(false);

            var accepted = 0;
            foreach (var (batch, count) in batches) {
                var failureMessage = accepted == 0
                    ? FailureMessage
                    : $"Failed to send all events. The first {accepted} of {events.Count} were accepted.";
                await EventHubsRequestExecutor.ExecuteAsync(
                    () => _producerClient.SendAsync(batch, cancellationToken), failureMessage, cancellationToken).ConfigureAwait(false);
                accepted += count;
            }
        }
        finally {
            foreach (var (batch, _) in batches) batch.Dispose();
        }
    }

    private async Task FillBatchesAsync(List<(EventDataBatch Batch, int Count)> batches, IReadOnlyList<EventData> events,
        CreateBatchOptions batchOptions, string parameterName, CancellationToken cancellationToken) {
        for (var index = 0; index < events.Count;) {
            var batch = await EventHubsRequestExecutor.ExecuteAsync(
                async () => await _producerClient.CreateBatchAsync(
                    new CreateBatchOptions { PartitionKey = batchOptions.PartitionKey, PartitionId = batchOptions.PartitionId }, cancellationToken).ConfigureAwait(false),
                FailureMessage, cancellationToken).ConfigureAwait(false);
            batches.Add((batch, 0));

            var count = 0;
            while (index < events.Count && TryAdd(batch, events[index], index, parameterName)) {
                count++;
                index++;
            }

            if (count == 0)
                throw new AzureServiceException(
                    $"The event at index {index} is too large for the event hub, which accepts {batch.MaximumSizeInBytes} bytes in one request. No events were sent.",
                    EventHubsException.FailureReason.MessageSizeExceeded.ToString(), null, null);
            batches[batches.Count - 1] = (batch, count);
        }
    }

    private static bool TryAdd(EventDataBatch batch, EventData eventData, int index, string parameterName) {
        try {
            return batch.TryAdd(eventData);
        }
        catch (SerializationException error) {
            throw new ArgumentException($"The event at index {index} has a property of a type that cannot be sent.", parameterName, error);
        }
    }
}

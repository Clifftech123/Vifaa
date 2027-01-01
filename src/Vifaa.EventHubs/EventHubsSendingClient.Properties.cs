namespace Vifaa.EventHubs;

public partial class EventHubsSendingClient {
    /// <inheritdoc/>
    public async Task SendEventsToPartitionAsync(string partitionId, IEnumerable<EventHubsOutgoingEvent> outgoingEvents, CancellationToken cancellationToken = default) {
        Guard.NotBlank(partitionId, nameof(partitionId));
        if (outgoingEvents == null) throw new ArgumentNullException(nameof(outgoingEvents));
        var events = outgoingEvents
            .Select(outgoingEvent => EventDataMapper.ToEventData(
                outgoingEvent ?? throw new ArgumentException("An event is null.", nameof(outgoingEvents)), nameof(outgoingEvents)))
            .ToList();
        await SendAsync(events, new CreateBatchOptions { PartitionId = partitionId }, nameof(outgoingEvents), cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<EventHubsDetails> GetEventHubDetailsAsync(CancellationToken cancellationToken = default) {
        ThrowIfDisposed();
        var properties = await EventHubsRequestExecutor.ExecuteAsync(
            () => _producerClient.GetEventHubPropertiesAsync(cancellationToken),
            "Failed to get the properties of the event hub.", cancellationToken).ConfigureAwait(false);
        return EventHubsPropertiesMapper.ToEventHubsDetails(properties);
    }

    /// <inheritdoc/>
    public async Task<EventHubsPartitionDetails> GetPartitionDetailsAsync(string partitionId, CancellationToken cancellationToken = default) {
        Guard.NotBlank(partitionId, nameof(partitionId));
        ThrowIfDisposed();
        var properties = await EventHubsRequestExecutor.ExecuteAsync(
            () => _producerClient.GetPartitionPropertiesAsync(partitionId, cancellationToken),
            $"Failed to get the properties of partition '{partitionId}'.", cancellationToken).ConfigureAwait(false);
        return EventHubsPropertiesMapper.ToEventHubsPartitionDetails(properties);
    }
}

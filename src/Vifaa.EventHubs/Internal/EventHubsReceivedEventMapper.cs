namespace Vifaa.EventHubs.Internal;

/// <summary>Turns what the SDK read into an <see cref="EventHubsReceivedEvent"/>.</summary>
internal static class EventHubsReceivedEventMapper {
    internal static EventHubsReceivedEvent ToEventHubsReceivedEvent(ProcessEventArgs args) {
        var partitionId = args.Partition.PartitionId;
        return new EventHubsReceivedEvent(args.Data, partitionId, cancellationToken => EventHubsRequestExecutor.ExecuteAsync(
            () => args.UpdateCheckpointAsync(cancellationToken),
            $"Failed to save the checkpoint of partition '{partitionId}'.", cancellationToken));
    }
}

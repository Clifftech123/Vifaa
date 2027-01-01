namespace Vifaa.EventHubs.Internal;

/// <summary>Turns the SDK's event hub and partition properties into Vifaa models.</summary>
internal static class EventHubsPropertiesMapper {
    internal static EventHubsDetails ToEventHubsDetails(EventHubProperties properties) => new() {
        Name = properties.Name,
        CreatedOn = properties.CreatedOn,
        PartitionIds = properties.PartitionIds.ToList()
    };

    internal static EventHubsPartitionDetails ToEventHubsPartitionDetails(PartitionProperties properties) => new() {
        Id = properties.Id,
        IsEmpty = properties.IsEmpty,
        BeginningSequenceNumber = properties.BeginningSequenceNumber,
        LastEnqueuedSequenceNumber = properties.LastEnqueuedSequenceNumber,
        LastEnqueuedOffset = properties.LastEnqueuedOffsetString,
        LastEnqueuedOn = properties.LastEnqueuedTime
    };
}

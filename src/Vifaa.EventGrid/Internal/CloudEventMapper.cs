namespace Vifaa.EventGrid.Internal;

/// <summary>Turns an event to send into the SDK's <see cref="CloudEvent"/>.</summary>
internal static class CloudEventMapper {
    // Always a new object: while tracing is on, the SDK adds attributes to the events it sends.
    internal static CloudEvent ToCloudEvent(EventGridOutgoingEvent outgoingEvent) {
        var cloudEvent = new CloudEvent(outgoingEvent.Source, outgoingEvent.Type, BinaryData.FromBytes(outgoingEvent.Data),
            outgoingEvent.DataContentType, outgoingEvent.IsJson ? CloudEventDataFormat.Json : CloudEventDataFormat.Binary) {
            Id = outgoingEvent.Id,
            Time = outgoingEvent.Time,
            Subject = outgoingEvent.Subject,
            DataSchema = outgoingEvent.DataSchema
        };
        // The SDK checks each name and value here, before anything is sent.
        foreach (var attribute in outgoingEvent.ExtensionAttributes)
            cloudEvent.ExtensionAttributes.Add(attribute.Key, attribute.Value);
        return cloudEvent;
    }
}

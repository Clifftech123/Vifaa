namespace Vifaa.EventHubs.Internal;

/// <summary>Turns an event to send into the SDK's <see cref="EventData"/>.</summary>
internal static class EventDataMapper {
    internal static EventData ToEventData(EventHubsOutgoingEvent outgoingEvent, string parameterName) {
        if (outgoingEvent.Body == null) throw new ArgumentException("The body of an event cannot be null.", parameterName);
        var eventData = new EventData(outgoingEvent.Body);
        if (outgoingEvent.MessageId != null) eventData.MessageId = outgoingEvent.MessageId;
        if (outgoingEvent.ContentType != null) eventData.ContentType = outgoingEvent.ContentType;
        if (outgoingEvent.CorrelationId != null) eventData.CorrelationId = outgoingEvent.CorrelationId;
        foreach (var property in outgoingEvent.Properties) eventData.Properties.Add(property.Key, property.Value);
        return eventData;
    }
}

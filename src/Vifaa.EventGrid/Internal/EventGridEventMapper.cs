namespace Vifaa.EventGrid.Internal;

/// <summary>Turns an <see cref="EventGridOutgoingEvent"/> into the older Event Grid format.</summary>
internal static class EventGridEventMapper {
    internal const string DefaultDataVersion = "1.0";

    internal static EventGridEvent ToEventGridEvent(EventGridOutgoingEvent outgoingEvent) {
        // The Event Grid format has no content type or extension attributes, and its data is always JSON.
        if (!outgoingEvent.IsJson)
            throw new ArgumentException("An Event Grid schema topic takes JSON data only. Use FromJson or FromText.", nameof(outgoingEvent));
        if (outgoingEvent.ExtensionAttributes.Count > 0)
            throw new ArgumentException("An Event Grid schema topic has no extension attributes.", nameof(outgoingEvent));
        return new EventGridEvent(outgoingEvent.Subject ?? outgoingEvent.Source, outgoingEvent.Type,
            outgoingEvent.DataVersion ?? DefaultDataVersion, BinaryData.FromBytes(outgoingEvent.Data)) {
            Id = outgoingEvent.Id,
            EventTime = outgoingEvent.Time,
            Topic = null
        };
    }
}

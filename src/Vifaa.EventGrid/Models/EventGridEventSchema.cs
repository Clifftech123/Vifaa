namespace Vifaa.EventGrid.Models;

/// <summary>The event format a topic or domain takes. It is chosen when the topic is created.</summary>
public enum EventGridEventSchema {
    /// <summary>CloudEvents 1.0, the open standard. The default, and the format Microsoft recommends.</summary>
    CloudEvents = 0,

    /// <summary>The older Event Grid format, with a subject, an event type and a data version.</summary>
    EventGrid = 1
}

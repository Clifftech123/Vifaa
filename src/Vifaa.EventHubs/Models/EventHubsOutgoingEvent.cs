namespace Vifaa.EventHubs.Models;

/// <summary>An event to send.</summary>
public class EventHubsOutgoingEvent {
    /// <summary>The content of the event.</summary>
    public BinaryData Body { get; set; } = BinaryData.FromString(string.Empty);

    /// <summary>
    /// Optional. An identifier of your own. Event Hubs does not use it, but readers can, to recognise an event they
    /// have already handled.
    /// </summary>
    public string? MessageId { get; set; }

    /// <summary>Optional. The type of the content, such as <c>application/json</c>.</summary>
    public string? ContentType { get; set; }

    /// <summary>Optional. Ties the event to another one.</summary>
    public string? CorrelationId { get; set; }

    /// <summary>
    /// Your own name and value pairs, for readers of the event. Use simple values such as text, numbers and dates.
    /// </summary>
    public IDictionary<string, object> Properties { get; } = new Dictionary<string, object>();

    /// <summary>Creates an event with an empty body.</summary>
    public EventHubsOutgoingEvent() {
    }

    /// <summary>Creates an event with a text body.</summary>
    /// <param name="body">The text.</param>
    /// <exception cref="ArgumentNullException"><paramref name="body"/> is null.</exception>
    public EventHubsOutgoingEvent(string body) =>
        Body = BinaryData.FromString(body ?? throw new ArgumentNullException(nameof(body)));
}

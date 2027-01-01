namespace Vifaa.EventGrid;

public partial class EventGridPublishingClient {
    // Azure takes at most this many events in one request.
    private const int MaxEventsPerRequest = 5000;

    /// <summary>
    /// The <see cref="SendEventAsync"/> operation publishes one event to the topic or domain.
    /// </summary>
    /// <param name="outgoingEvent">
    /// The event to publish. It can be up to 1 MB.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when Event Grid has accepted the event. Delivery to subscribers follows later.
    /// </returns>
    /// <remarks>
    /// <para>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service. The status is 413 when the event is too large.
    /// </para>
    /// <para>
    /// A request that is retried can publish the event twice. Both copies have the same
    /// <see cref="EventGridOutgoingEvent.Id"/>, so receivers can drop the second.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An extension attribute has a name or value that is not allowed.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task SendEventAsync(EventGridOutgoingEvent outgoingEvent, CancellationToken cancellationToken = default) {
        if (outgoingEvent == null) throw new ArgumentNullException(nameof(outgoingEvent));
        return SendAsync([outgoingEvent], "Failed to publish an event.", cancellationToken);
    }

    /// <summary>
    /// The <see cref="SendEventsAsync"/> operation publishes several events in one request. Nothing is sent when the
    /// sequence is empty.
    /// </summary>
    /// <param name="outgoingEvents">
    /// The events to publish: up to 5,000, and up to 1 MB together.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when Event Grid has accepted the events. Delivery to subscribers follows later.
    /// </returns>
    /// <remarks>
    /// <para>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the HTTP status and the error
    /// code of the service. The status is 413 when the events are too large together. They are never split
    /// over several requests, so there is one result for all of them.
    /// </para>
    /// <para>
    /// A request that is retried can publish the events twice, and after a failure such as a timeout they may have been
    /// published already. Send the same objects again: they keep their <see cref="EventGridOutgoingEvent.Id"/>, so
    /// receivers can drop duplicates.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// There are more than 5,000 events, one of them is <c>null</c>, or an extension attribute has a name or value that
    /// is not allowed. Nothing was sent.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task SendEventsAsync(IEnumerable<EventGridOutgoingEvent> outgoingEvents, CancellationToken cancellationToken = default) {
        if (outgoingEvents == null) throw new ArgumentNullException(nameof(outgoingEvents));
        var events = new List<EventGridOutgoingEvent>();
        foreach (var outgoingEvent in outgoingEvents) {
            if (outgoingEvent == null) throw new ArgumentException("An event is null.", nameof(outgoingEvents));
            if (events.Count == MaxEventsPerRequest)
                throw new ArgumentException($"Send at most {MaxEventsPerRequest} events at a time.", nameof(outgoingEvents));
            events.Add(outgoingEvent);
        }

        // Mapped before sending, so a bad event fails here and nothing is sent.
        return SendAsync(events, "Failed to publish events.", cancellationToken);
    }

    /// <inheritdoc/>
    public Task SendEncodedEventsAsync(ReadOnlyMemory<byte> events, CancellationToken cancellationToken = default) {
        if (events.IsEmpty) throw new ArgumentException("The events are empty.", nameof(events));
        // Check the shape here: Azure would answer a bare object or other JSON with a less helpful 400.
        using (var document = ParseArray(events)) {
            if (document.RootElement.GetArrayLength() > MaxEventsPerRequest)
                throw new ArgumentException($"Send at most {MaxEventsPerRequest} events at a time.", nameof(events));
        }
        return EventGridRequestExecutor.ExecuteAsync(
            () => _schema == EventGridEventSchema.CloudEvents
                ? _publisherClient.SendEncodedCloudEventsAsync(events, cancellationToken)
                : _publisherClient.SendEventsAsync(SplitArray(events), cancellationToken),
            "Failed to publish events.", cancellationToken);
    }

    private Task SendAsync(List<EventGridOutgoingEvent> events, string failureMessage, CancellationToken cancellationToken) {
        if (_schema == EventGridEventSchema.CloudEvents) {
            var cloudEvents = events.Select(CloudEventMapper.ToCloudEvent).ToList();
            return EventGridRequestExecutor.ExecuteAsync(
                () => cloudEvents.Count == 0 ? Task.CompletedTask : _publisherClient.SendEventsAsync(cloudEvents, cancellationToken),
                failureMessage, cancellationToken);
        }
        var gridEvents = events.Select(EventGridEventMapper.ToEventGridEvent).ToList();
        return EventGridRequestExecutor.ExecuteAsync(
            () => gridEvents.Count == 0 ? Task.CompletedTask : _publisherClient.SendEventsAsync(gridEvents, cancellationToken),
            failureMessage, cancellationToken);
    }

    private static System.Text.Json.JsonDocument ParseArray(ReadOnlyMemory<byte> events) {
        System.Text.Json.JsonDocument document;
        try {
            document = System.Text.Json.JsonDocument.Parse(events);
        }
        catch (System.Text.Json.JsonException error) {
            throw new ArgumentException("The events are not valid JSON.", nameof(events), error);
        }
        if (document.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array) {
            document.Dispose();
            throw new ArgumentException("The events must be a JSON array.", nameof(events));
        }
        return document;
    }

    private static List<BinaryData> SplitArray(ReadOnlyMemory<byte> events) {
        using var document = System.Text.Json.JsonDocument.Parse(events);
        return document.RootElement.EnumerateArray().Select(element => BinaryData.FromString(element.GetRawText())).ToList();
    }
}

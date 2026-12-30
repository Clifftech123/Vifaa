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
        return SendAsync([CloudEventMapper.ToCloudEvent(outgoingEvent)], "Failed to publish an event.", cancellationToken);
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
        var cloudEvents = new List<CloudEvent>();
        foreach (var outgoingEvent in outgoingEvents) {
            if (outgoingEvent == null) throw new ArgumentException("An event is null.", nameof(outgoingEvents));
            if (cloudEvents.Count == MaxEventsPerRequest)
                throw new ArgumentException($"Send at most {MaxEventsPerRequest} events at a time.", nameof(outgoingEvents));
            cloudEvents.Add(CloudEventMapper.ToCloudEvent(outgoingEvent));
        }

        return SendAsync(cloudEvents, "Failed to publish events.", cancellationToken);
    }

    private Task SendAsync(List<CloudEvent> cloudEvents, string failureMessage, CancellationToken cancellationToken) =>
        EventGridRequestExecutor.ExecuteAsync(
            () => cloudEvents.Count == 0 ? Task.CompletedTask : _publisherClient.SendEventsAsync(cloudEvents, cancellationToken),
            failureMessage, cancellationToken);
}

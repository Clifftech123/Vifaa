namespace Vifaa.EventGrid;

/// <summary>Publishes events to an Azure Event Grid custom topic or domain, in the CloudEvents 1.0 format.</summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddEventGridPublishing(...)</c> and inject this interface. One registration works with one topic or domain.</para>
/// <para>The topic or domain must be created with the CloudEvents 1.0 input schema. Topics in an Event Grid namespace are not supported.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/eventgrid.md">the Vifaa Event Grid guide</see>.</para>
/// </remarks>
public interface IEventGridPublishingClient {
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
    Task SendEventAsync(EventGridOutgoingEvent outgoingEvent, CancellationToken cancellationToken = default);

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
    Task SendEventsAsync(IEnumerable<EventGridOutgoingEvent> outgoingEvents, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendEncodedEventsAsync"/> operation sends events that are already JSON, such as ones
    /// forwarded from elsewhere, without reading them into objects.
    /// </summary>
    /// <param name="events">
    /// A JSON array of up to 5000 events, in the format of the topic: CloudEvents, or the Event Grid format.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// The request is at most 1 MB. An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It
    /// carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SendEncodedEventsAsync(ReadOnlyMemory<byte> events, CancellationToken cancellationToken = default);
}

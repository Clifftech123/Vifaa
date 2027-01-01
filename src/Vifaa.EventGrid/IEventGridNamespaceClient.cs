namespace Vifaa.EventGrid;

/// <summary>
/// Sends events to an Event Grid namespace topic, and receives them from its subscriptions with pull delivery:
/// receive, then acknowledge, release or reject each event.
/// </summary>
/// <remarks>
/// <para>Register it with <c>services.AddVifaa().AddEventGridNamespace(options => ...)</c> and inject this interface.</para>
/// <para>Namespace topics take CloudEvents only. For custom topics and domains, use <see cref="IEventGridPublishingClient"/>.</para>
/// <para>A received event is locked for the subscription's lock duration. Settle it before then, or it is delivered again.</para>
/// <para>Every method has an example in <see href="https://github.com/Clifftech123/Vifaa/blob/main/docs/eventgrid.md">the Vifaa Event Grid guide</see>.</para>
/// </remarks>
public interface IEventGridNamespaceClient {

    /// <summary>
    /// The <see cref="SendEventAsync"/> operation sends one event to the namespace topic.
    /// </summary>
    /// <param name="outgoingEvent">
    /// The event, made with <see cref="EventGridOutgoingEvent.FromJson{T}"/>,
    /// <see cref="EventGridOutgoingEvent.FromText"/> or <see cref="EventGridOutgoingEvent.FromBytes"/>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <remarks>
    /// An event is at most 1 MB. An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It
    /// carries the error code of the service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task SendEventAsync(EventGridOutgoingEvent outgoingEvent, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="SendEventsAsync"/> operation sends up to 1000 events to the namespace topic in one request.
    /// Either all of them are accepted, or none.
    /// </summary>
    /// <param name="outgoingEvents">
    /// The events. An empty list sends nothing.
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
    Task SendEventsAsync(IEnumerable<EventGridOutgoingEvent> outgoingEvents, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReceiveEventsAsync"/> operation receives and locks up to 100 events from a subscription.
    /// Settle each one with its lock token before the lock expires.
    /// </summary>
    /// <param name="subscriptionName">
    /// The name of the event subscription of the topic.
    /// </param>
    /// <param name="maxEvents">
    /// Optional. The most events to return, 1 to 100. The default is 1.
    /// </param>
    /// <param name="maxWaitTime">
    /// Optional. How long to wait for events when there are none: 10 to 120 seconds. The default is 60 seconds.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IReadOnlyList{T}"/> of <see cref="EventGridReceivedEvent"/>. Empty when nothing arrived in
    /// time.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxEvents"/> or <paramref name="maxWaitTime"/> is out of range.
    /// </exception>
    Task<IReadOnlyList<EventGridReceivedEvent>> ReceiveEventsAsync(string subscriptionName, int maxEvents = 1, TimeSpan? maxWaitTime = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="AcknowledgeEventsAsync"/> operation marks received events as handled, which removes them from
    /// the subscription.
    /// </summary>
    /// <param name="subscriptionName">
    /// The name of the event subscription of the topic.
    /// </param>
    /// <param name="lockTokens">
    /// The lock tokens of the received events: 1 to 1000.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="EventGridSettlementResult"/> with the tokens that applied and the ones that did not, such as
    /// expired locks.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<EventGridSettlementResult> AcknowledgeEventsAsync(string subscriptionName, IEnumerable<string> lockTokens, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="ReleaseEventsAsync"/> operation gives received events back, to be received again, such as
    /// when the handler could not finish.
    /// </summary>
    /// <param name="subscriptionName">
    /// The name of the event subscription of the topic.
    /// </param>
    /// <param name="lockTokens">
    /// The lock tokens of the received events: 1 to 1000.
    /// </param>
    /// <param name="delay">
    /// Optional. How long the events wait before they can be received again. The default is none.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="EventGridSettlementResult"/> with the tokens that applied and the ones that did not, such as
    /// expired locks.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="delay"/> is not one of the defined values.
    /// </exception>
    Task<EventGridSettlementResult> ReleaseEventsAsync(string subscriptionName, IEnumerable<string> lockTokens, EventGridReleaseDelay delay = EventGridReleaseDelay.None, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RejectEventsAsync"/> operation marks received events as ones that cannot be handled. They go
    /// to the dead-letter destination, if the subscription has one.
    /// </summary>
    /// <param name="subscriptionName">
    /// The name of the event subscription of the topic.
    /// </param>
    /// <param name="lockTokens">
    /// The lock tokens of the received events: 1 to 1000.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="EventGridSettlementResult"/> with the tokens that applied and the ones that did not, such as
    /// expired locks.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<EventGridSettlementResult> RejectEventsAsync(string subscriptionName, IEnumerable<string> lockTokens, CancellationToken cancellationToken = default);

    /// <summary>
    /// The <see cref="RenewEventLocksAsync"/> operation extends the locks of received events, for a handler that
    /// needs more time.
    /// </summary>
    /// <param name="subscriptionName">
    /// The name of the event subscription of the topic.
    /// </param>
    /// <param name="lockTokens">
    /// The lock tokens of the received events: 1 to 1000.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="EventGridSettlementResult"/> with the tokens that applied and the ones that did not, such as
    /// expired locks.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureServiceException"/> will be thrown if a failure occurs. It carries the error code of the
    /// service.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// An argument is empty or not valid.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    Task<EventGridSettlementResult> RenewEventLocksAsync(string subscriptionName, IEnumerable<string> lockTokens, CancellationToken cancellationToken = default);
}

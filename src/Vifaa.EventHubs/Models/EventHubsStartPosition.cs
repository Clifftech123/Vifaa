namespace Vifaa.EventHubs.Models;

/// <summary>Where reading a partition starts.</summary>
public sealed class EventHubsStartPosition {
    private EventHubsStartPosition(EventPosition position) => Position = position;

    /// <summary>From the oldest event the partition still keeps.</summary>
    public static EventHubsStartPosition Earliest { get; } = new(EventPosition.Earliest);

    /// <summary>From the events that arrive after reading starts.</summary>
    public static EventHubsStartPosition Latest { get; } = new(EventPosition.Latest);

    /// <summary>The <see cref="FromSequenceNumber"/> operation starts at a sequence number.</summary>
    /// <param name="sequenceNumber">The sequence number.</param>
    /// <param name="isInclusive">Optional. <c>true</c>, the default, to include that event; <c>false</c> to start after it.</param>
    /// <returns>An <see cref="EventHubsStartPosition"/> at that event.</returns>
    public static EventHubsStartPosition FromSequenceNumber(long sequenceNumber, bool isInclusive = true) =>
        new(EventPosition.FromSequenceNumber(sequenceNumber, isInclusive));

    /// <summary>The <see cref="FromEnqueuedTime"/> operation starts with the first event that arrived after a time.</summary>
    /// <param name="enqueuedTime">The time.</param>
    /// <returns>An <see cref="EventHubsStartPosition"/> at that time.</returns>
    public static EventHubsStartPosition FromEnqueuedTime(DateTimeOffset enqueuedTime) => new(EventPosition.FromEnqueuedTime(enqueuedTime));

    internal EventPosition Position { get; }
}

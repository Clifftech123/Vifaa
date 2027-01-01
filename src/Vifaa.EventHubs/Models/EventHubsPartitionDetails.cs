namespace Vifaa.EventHubs.Models;

/// <summary>The state of one partition of an event hub.</summary>
public class EventHubsPartitionDetails {
    /// <summary>The id of the partition.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Whether the partition holds no events.</summary>
    public bool IsEmpty { get; set; }

    /// <summary>The sequence number of the oldest event the partition still keeps.</summary>
    public long BeginningSequenceNumber { get; set; }

    /// <summary>The sequence number of the newest event.</summary>
    public long LastEnqueuedSequenceNumber { get; set; }

    /// <summary>The offset of the newest event.</summary>
    public string? LastEnqueuedOffset { get; set; }

    /// <summary>When the newest event arrived.</summary>
    public DateTimeOffset LastEnqueuedOn { get; set; }
}

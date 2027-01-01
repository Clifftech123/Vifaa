namespace Vifaa.EventHubs.Models;

/// <summary>The properties of an event hub.</summary>
public class EventHubsDetails {
    /// <summary>The name of the event hub.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>When the event hub was created.</summary>
    public DateTimeOffset CreatedOn { get; set; }

    /// <summary>The ids of its partitions, such as <c>0</c> to <c>3</c>.</summary>
    public IReadOnlyList<string> PartitionIds { get; set; } = [];
}

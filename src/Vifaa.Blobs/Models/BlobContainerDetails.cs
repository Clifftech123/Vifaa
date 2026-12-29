namespace Vifaa.Blobs.Models;

/// <summary>A container and its properties.</summary>
public class BlobContainerDetails {
    /// <summary>The container name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Identifies this version of the container.</summary>
    public string? ETag { get; set; }

    /// <summary>When the container was last changed.</summary>
    public DateTimeOffset LastModified { get; set; }

    /// <summary>The lease state, when there is one.</summary>
    public string? LeaseState { get; set; }

    /// <summary>Whether the container is locked or unlocked by a lease.</summary>
    public string? LeaseStatus { get; set; }

    /// <summary>Whether an immutability policy applies.</summary>
    public bool HasImmutabilityPolicy { get; set; }

    /// <summary>Whether a legal hold applies.</summary>
    public bool HasLegalHold { get; set; }

    /// <summary>The metadata stored with the container. Keys ignore case.</summary>
    public IDictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}

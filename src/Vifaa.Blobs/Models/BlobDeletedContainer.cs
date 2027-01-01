namespace Vifaa.Blobs.Models;

/// <summary>A soft-deleted container that can still be restored.</summary>
public class BlobDeletedContainer {
    /// <summary>The container name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The version to pass to <see cref="IBlobStorageClient.UndeleteContainerAsync"/>.</summary>
    public string VersionId { get; set; } = string.Empty;

    /// <summary>When the container was deleted.</summary>
    public DateTimeOffset? DeletedOn { get; set; }

    /// <summary>How many days are left to restore it.</summary>
    public int? RemainingRetentionDays { get; set; }
}

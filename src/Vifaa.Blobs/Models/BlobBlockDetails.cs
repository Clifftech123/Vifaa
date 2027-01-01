namespace Vifaa.Blobs.Models;

/// <summary>One block of a block blob.</summary>
public class BlobBlockDetails {
    /// <summary>The name given to the block when it was staged.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>The size in bytes.</summary>
    public long Size { get; set; }
}

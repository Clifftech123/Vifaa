namespace Vifaa.Blobs.Models;

/// <summary>A range of a page blob.</summary>
public class BlobPageRange {
    /// <summary>Where the range starts, in bytes.</summary>
    public long Offset { get; set; }

    /// <summary>How many bytes the range covers.</summary>
    public long Length { get; set; }

    /// <summary>Whether the range was cleared since the snapshot it was compared with.</summary>
    public bool IsCleared { get; set; }
}

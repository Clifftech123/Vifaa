namespace Vifaa.Blobs.Models;

/// <summary>What Azure returns after a blob is uploaded.</summary>
public class BlobUploadResult {
    /// <summary>Identifies this version of the blob. It changes every time the blob is written.</summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>When the blob was written.</summary>
    public DateTimeOffset LastModified { get; set; }
}

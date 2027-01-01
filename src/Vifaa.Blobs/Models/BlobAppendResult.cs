namespace Vifaa.Blobs.Models;

/// <summary>What Azure returns after data is added to an append blob.</summary>
public class BlobAppendResult {
    /// <summary>Where the data was written, in bytes from the start of the blob.</summary>
    public long Offset { get; set; }

    /// <summary>How many blocks the blob has now. An append blob has at most 50,000.</summary>
    public int CommittedBlockCount { get; set; }

    /// <summary>Identifies this version of the blob.</summary>
    public string ETag { get; set; } = string.Empty;
}

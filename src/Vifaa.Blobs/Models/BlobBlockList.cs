namespace Vifaa.Blobs.Models;

/// <summary>The blocks of a block blob.</summary>
public class BlobBlockList {
    /// <summary>The blocks that make up the blob, in order.</summary>
    public IReadOnlyList<BlobBlockDetails> CommittedBlocks { get; set; } = [];

    /// <summary>The blocks staged but not yet committed.</summary>
    public IReadOnlyList<BlobBlockDetails> UncommittedBlocks { get; set; } = [];
}

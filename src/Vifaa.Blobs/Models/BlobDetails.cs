namespace Vifaa.Blobs.Models;

/// <summary>A blob and its properties.</summary>
public class BlobDetails {
    /// <summary>The blob name, including any virtual folders.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The container that holds the blob.</summary>
    public string ContainerName { get; set; } = string.Empty;

    /// <summary>The size in bytes.</summary>
    public long Size { get; set; }

    /// <summary>The MIME type.</summary>
    public string? ContentType { get; set; }

    /// <summary>The MD5 hash of the content, in Base64, when Azure has one.</summary>
    public string? ContentHash { get; set; }

    /// <summary>When the blob was created.</summary>
    public DateTimeOffset? CreatedOn { get; set; }

    /// <summary>When the blob was last changed.</summary>
    public DateTimeOffset? LastModified { get; set; }

    /// <summary>Identifies this version of the blob.</summary>
    public string? ETag { get; set; }

    /// <summary>Block, Page or Append.</summary>
    public string? BlobType { get; set; }

    /// <summary>The metadata stored with the blob. Keys ignore case.</summary>
    public IDictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The access tier, such as <c>Hot</c> or <c>Archive</c>, when the account supports tiers.</summary>
    public string? AccessTier { get; set; }

    /// <summary>Set while an archived blob is being moved back to a readable tier; otherwise null.</summary>
    public string? ArchiveStatus { get; set; }
}

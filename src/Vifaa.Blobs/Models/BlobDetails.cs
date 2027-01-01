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

    /// <summary>The cache control header, such as <c>max-age=3600</c>.</summary>
    public string? CacheControl { get; set; }

    /// <summary>The content encoding header, such as <c>gzip</c>.</summary>
    public string? ContentEncoding { get; set; }

    /// <summary>The content language header.</summary>
    public string? ContentLanguage { get; set; }

    /// <summary>The content disposition header, such as <c>attachment; filename=report.pdf</c>.</summary>
    public string? ContentDisposition { get; set; }

    /// <summary>The version ID, when versioning is on.</summary>
    public string? VersionId { get; set; }

    /// <summary>Whether this is the current version, when versioning is on.</summary>
    public bool? IsLatestVersion { get; set; }

    /// <summary>Whether the blob is soft-deleted.</summary>
    public bool IsDeleted { get; set; }

    /// <summary>The lease state, such as <c>available</c> or <c>leased</c>.</summary>
    public string? LeaseState { get; set; }

    /// <summary>How many index tags the blob has.</summary>
    public int TagCount { get; set; }

    /// <summary>Whether a legal hold applies.</summary>
    public bool HasLegalHold { get; set; }

    /// <summary>Until when an immutability policy keeps the blob from changing, when it has one.</summary>
    public DateTimeOffset? ImmutableUntil { get; set; }

    /// <summary>Whether an append blob is sealed, and so read-only.</summary>
    public bool IsSealed { get; set; }

    /// <summary>The ID of the last copy into this blob, when there was one.</summary>
    public string? CopyId { get; set; }

    /// <summary>The state of the last copy into this blob: <c>pending</c>, <c>success</c>, <c>aborted</c> or <c>failed</c>.</summary>
    public string? CopyStatus { get; set; }

    /// <summary>Why the last copy failed or was aborted.</summary>
    public string? CopyStatusDescription { get; set; }
}

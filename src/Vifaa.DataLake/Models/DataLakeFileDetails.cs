namespace Vifaa.DataLake.Models;

/// <summary>The properties and metadata of a file.</summary>
public class DataLakeFileDetails {
    /// <summary>The file system that holds the file.</summary>
    public string FileSystemName { get; set; } = string.Empty;

    /// <summary>The path inside the file system.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>The size in bytes.</summary>
    public long Size { get; set; }

    /// <summary>The MIME type, such as <c>text/csv</c>.</summary>
    public string? ContentType { get; set; }

    /// <summary>The MD5 hash of the content, in Base64, when one was stored. An upload through this package does not store one.</summary>
    public string? ContentHash { get; set; }

    /// <summary>When the file was created.</summary>
    public DateTimeOffset CreatedOn { get; set; }

    /// <summary>When the file was last changed.</summary>
    public DateTimeOffset LastModified { get; set; }

    /// <summary>Identifies this version of the file. It changes every time the file is written.</summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>The access tier, such as <c>Hot</c> or <c>Archive</c>, when the account supports tiers.</summary>
    public string? AccessTier { get; set; }

    /// <summary>Name and value pairs stored with the file. Keys ignore case.</summary>
    public IDictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The owner, as a Microsoft Entra object id or <c>$superuser</c>.</summary>
    public string? Owner { get; set; }

    /// <summary>The owning group.</summary>
    public string? Group { get; set; }

    /// <summary>The POSIX permissions, such as <c>rw-r-----</c>.</summary>
    public string? Permissions { get; set; }

    /// <summary>The Cache-Control header the file is served with.</summary>
    public string? CacheControl { get; set; }

    /// <summary>The Content-Encoding header, such as <c>gzip</c>.</summary>
    public string? ContentEncoding { get; set; }

    /// <summary>The Content-Language header.</summary>
    public string? ContentLanguage { get; set; }

    /// <summary>The Content-Disposition header, such as <c>attachment; filename=report.csv</c>.</summary>
    public string? ContentDisposition { get; set; }

    /// <summary>Whether the file is leased, such as <c>available</c> or <c>leased</c>.</summary>
    public string? LeaseState { get; set; }

    /// <summary>When the file is set to be deleted, if a deletion was scheduled.</summary>
    public DateTimeOffset? ExpiresOn { get; set; }
}

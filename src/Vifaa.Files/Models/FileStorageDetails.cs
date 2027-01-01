namespace Vifaa.Files.Models;

/// <summary>The properties and metadata of a file.</summary>
public class FileStorageDetails {
    /// <summary>The share that holds the file.</summary>
    public string ShareName { get; set; } = string.Empty;

    /// <summary>The path inside the share.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>The size in bytes.</summary>
    public long Size { get; set; }

    /// <summary>The content type, such as <c>application/pdf</c>.</summary>
    public string? ContentType { get; set; }

    /// <summary>The MD5 hash of the content as Base64, when one was stored.</summary>
    public string? ContentHash { get; set; }

    /// <summary>When the file was created.</summary>
    public DateTimeOffset? CreatedOn { get; set; }

    /// <summary>When the file was last written.</summary>
    public DateTimeOffset LastModified { get; set; }

    /// <summary>Identifies this version of the file. It changes every time the file is written.</summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>Name and value pairs stored with the file. Keys ignore case.</summary>
    public IDictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The Cache-Control header the file is served with.</summary>
    public string? CacheControl { get; set; }

    /// <summary>The Content-Encoding header, such as <c>gzip</c>.</summary>
    public string? ContentEncoding { get; set; }

    /// <summary>The Content-Language header.</summary>
    public string? ContentLanguage { get; set; }

    /// <summary>The Content-Disposition header, such as <c>attachment; filename=report.pdf</c>.</summary>
    public string? ContentDisposition { get; set; }

    /// <summary>Whether the file is leased, such as <c>available</c> or <c>leased</c>.</summary>
    public string? LeaseState { get; set; }

    /// <summary>The id of the last copy into the file, if there was one.</summary>
    public string? CopyId { get; set; }

    /// <summary>The state of that copy: <c>pending</c>, <c>success</c>, <c>aborted</c> or <c>failed</c>.</summary>
    public string? CopyStatus { get; set; }

    /// <summary>Why that copy failed, when it did.</summary>
    public string? CopyStatusDescription { get; set; }
}

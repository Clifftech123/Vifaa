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
}

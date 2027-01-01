namespace Vifaa.Files.Models;

/// <summary>The properties and metadata of a directory.</summary>
public class FileDirectoryDetails {
    /// <summary>The share that holds the directory.</summary>
    public string ShareName { get; set; } = string.Empty;

    /// <summary>The path inside the share.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>When the directory was created.</summary>
    public DateTimeOffset? CreatedOn { get; set; }

    /// <summary>When the directory or its properties last changed.</summary>
    public DateTimeOffset LastModified { get; set; }

    /// <summary>Identifies this version of the directory's properties.</summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>Name and value pairs stored with the directory. Keys ignore case.</summary>
    public IDictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}

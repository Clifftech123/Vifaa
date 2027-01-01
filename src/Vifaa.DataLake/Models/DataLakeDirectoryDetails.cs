namespace Vifaa.DataLake.Models;

/// <summary>The properties, owner, permissions and metadata of a directory.</summary>
public class DataLakeDirectoryDetails {
    /// <summary>The file system that holds the directory.</summary>
    public string FileSystemName { get; set; } = string.Empty;

    /// <summary>The path inside the file system.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>The owner, as a Microsoft Entra object id or <c>$superuser</c>.</summary>
    public string? Owner { get; set; }

    /// <summary>The owning group.</summary>
    public string? Group { get; set; }

    /// <summary>The POSIX permissions, such as <c>rwxr-x---</c>.</summary>
    public string? Permissions { get; set; }

    /// <summary>When the directory was created.</summary>
    public DateTimeOffset CreatedOn { get; set; }

    /// <summary>When the directory or its properties last changed.</summary>
    public DateTimeOffset LastModified { get; set; }

    /// <summary>Identifies this version of the properties.</summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>Name and value pairs stored with the directory. Keys ignore case.</summary>
    public IDictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}

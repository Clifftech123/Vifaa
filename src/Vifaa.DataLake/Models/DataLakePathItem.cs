namespace Vifaa.DataLake.Models;

/// <summary>A file or directory found in a file system.</summary>
public class DataLakePathItem {
    /// <summary>The name, without the directories above it.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The path inside the file system.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Whether this is a directory.</summary>
    public bool IsDirectory { get; set; }

    /// <summary>The size in bytes. It is null for a directory.</summary>
    public long? Size { get; set; }

    /// <summary>When the file or directory was last changed.</summary>
    public DateTimeOffset LastModified { get; set; }

    /// <summary>Identifies this version of the file or directory.</summary>
    public string ETag { get; set; } = string.Empty;
}

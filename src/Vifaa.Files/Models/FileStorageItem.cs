namespace Vifaa.Files.Models;

/// <summary>A file or directory found in a file share.</summary>
public class FileStorageItem {
    /// <summary>The name, without the directories above it.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The path inside the share.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Whether this is a directory.</summary>
    public bool IsDirectory { get; set; }

    /// <summary>The size in bytes. It is null for a directory.</summary>
    public long? Size { get; set; }
}

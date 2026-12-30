namespace Vifaa.Files.Models;

/// <summary>What Azure returns after a file is uploaded.</summary>
public class FileUploadResult {
    /// <summary>Identifies this version of the file.</summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>When the file was written.</summary>
    public DateTimeOffset LastModified { get; set; }
}

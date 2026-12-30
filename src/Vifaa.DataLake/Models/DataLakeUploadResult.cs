namespace Vifaa.DataLake.Models;

/// <summary>What Azure returns after a file is uploaded.</summary>
public class DataLakeUploadResult {
    /// <summary>Identifies this version of the file. It changes every time the file is written.</summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>When the file was written.</summary>
    public DateTimeOffset LastModified { get; set; }
}

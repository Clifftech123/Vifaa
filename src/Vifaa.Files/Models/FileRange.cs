namespace Vifaa.Files.Models;

/// <summary>A range of a file that holds data.</summary>
public class FileRange {
    /// <summary>Where the range starts, in bytes.</summary>
    public long Offset { get; set; }

    /// <summary>How many bytes the range covers.</summary>
    public long Length { get; set; }

    /// <summary>Whether the range was cleared since the snapshot it was compared with.</summary>
    public bool IsCleared { get; set; }
}

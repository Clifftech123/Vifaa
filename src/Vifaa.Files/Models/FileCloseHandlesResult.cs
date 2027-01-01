namespace Vifaa.Files.Models;

/// <summary>How many open handles were closed.</summary>
public class FileCloseHandlesResult {
    /// <summary>The handles that were closed.</summary>
    public int ClosedCount { get; set; }

    /// <summary>The handles that could not be closed, such as ones in use by a snapshot. Try again later.</summary>
    public int FailedCount { get; set; }
}

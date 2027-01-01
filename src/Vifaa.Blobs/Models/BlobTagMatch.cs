namespace Vifaa.Blobs.Models;

/// <summary>A blob found by its index tags.</summary>
public class BlobTagMatch {
    /// <summary>The container that holds the blob.</summary>
    public string ContainerName { get; set; } = string.Empty;

    /// <summary>The blob name, including any virtual folders.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The tags that matched the filter. Tag names are case-sensitive.</summary>
    public IDictionary<string, string> Tags { get; set; } = new Dictionary<string, string>();
}

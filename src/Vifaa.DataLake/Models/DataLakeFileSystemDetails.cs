namespace Vifaa.DataLake.Models;

/// <summary>The properties and metadata of a file system.</summary>
public class DataLakeFileSystemDetails {
    /// <summary>The name of the file system.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Who can read without signing in: <c>None</c>, <c>FileSystem</c> or <c>Path</c>.</summary>
    public string PublicAccess { get; set; } = "None";

    /// <summary>Whether the file system is leased, such as <c>available</c> or <c>leased</c>.</summary>
    public string? LeaseState { get; set; }

    /// <summary>Whether a time-based retention policy applies.</summary>
    public bool HasImmutabilityPolicy { get; set; }

    /// <summary>Whether a legal hold applies.</summary>
    public bool HasLegalHold { get; set; }

    /// <summary>When the file system or its properties last changed.</summary>
    public DateTimeOffset LastModified { get; set; }

    /// <summary>Identifies this version of the properties.</summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>Name and value pairs stored with the file system. Keys ignore case.</summary>
    public IDictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}

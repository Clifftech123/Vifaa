namespace Vifaa.Blobs.Models;

/// <summary>How often a blob is expected to be read. Colder tiers cost less to store and more to read.</summary>
public enum BlobAccessTier {
    /// <summary>Read often.</summary>
    Hot,

    /// <summary>Read occasionally.</summary>
    Cool,

    /// <summary>Read rarely.</summary>
    Cold,

    /// <summary>Kept offline. It has to be moved back before it can be read.</summary>
    Archive
}

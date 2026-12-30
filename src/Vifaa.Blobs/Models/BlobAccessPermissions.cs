namespace Vifaa.Blobs.Models;

/// <summary>What the holder of a SAS link may do.</summary>
[Flags]
public enum BlobAccessPermissions {
    /// <summary>Nothing.</summary>
    None = 0,

    /// <summary>Read content and properties.</summary>
    Read = 1,

    /// <summary>Append to an append blob.</summary>
    Add = 2,

    /// <summary>Create a new blob.</summary>
    Create = 4,

    /// <summary>Write content.</summary>
    Write = 8,

    /// <summary>Delete.</summary>
    Delete = 16,

    /// <summary>List the blobs in a container.</summary>
    List = 32,

    /// <summary>Everything above.</summary>
    All = Read | Add | Create | Write | Delete | List
}

namespace Vifaa.Tables.Models;

/// <summary>What a shared access signature for a table allows.</summary>
[Flags]
public enum TableAccessPermissions {
    /// <summary>Nothing. A signature needs at least one permission.</summary>
    None = 0,

    /// <summary>Read and query entities.</summary>
    Read = 1,

    /// <summary>Add entities.</summary>
    Add = 2,

    /// <summary>Update entities.</summary>
    Update = 4,

    /// <summary>Delete entities.</summary>
    Delete = 8,

    /// <summary>Every permission.</summary>
    All = Read | Add | Update | Delete
}

namespace Vifaa.DataLake.Models;

/// <summary>What a shared access signature for a path or file system allows.</summary>
[Flags]
public enum DataLakeAccessPermissions {
    /// <summary>Nothing. A signature needs at least one permission.</summary>
    None = 0,

    /// <summary>Read the content, properties and metadata.</summary>
    Read = 1,

    /// <summary>Append to a file.</summary>
    Add = 2,

    /// <summary>Create a file or directory.</summary>
    Create = 4,

    /// <summary>Write content, properties and metadata.</summary>
    Write = 8,

    /// <summary>Delete the file or directory.</summary>
    Delete = 16,

    /// <summary>List the paths in a directory or file system.</summary>
    List = 32,

    /// <summary>Rename or move the path.</summary>
    Move = 64,

    /// <summary>Read the owner, group, permissions and access control list.</summary>
    Execute = 128,

    /// <summary>Change the owner or group.</summary>
    ManageOwnership = 256,

    /// <summary>Change the permissions and access control list.</summary>
    ManageAccessControl = 512,

    /// <summary>Every permission.</summary>
    All = Read | Add | Create | Write | Delete | List | Move | Execute | ManageOwnership | ManageAccessControl
}

namespace Vifaa.Files.Models;

/// <summary>What a shared access signature for a file or share allows.</summary>
[Flags]
public enum FileAccessPermissions {
    /// <summary>Nothing. A signature needs at least one permission.</summary>
    None = 0,

    /// <summary>Read the content, properties and metadata.</summary>
    Read = 1,

    /// <summary>Create a file, or copy one into it.</summary>
    Create = 2,

    /// <summary>Write content, properties and metadata.</summary>
    Write = 4,

    /// <summary>Delete the file.</summary>
    Delete = 8,

    /// <summary>List the files and directories. Only a share signature can grant it.</summary>
    List = 16,

    /// <summary>Every permission.</summary>
    All = Read | Create | Write | Delete | List
}

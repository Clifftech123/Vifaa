namespace Vifaa.Queues.Models;

/// <summary>What a shared access signature for a queue allows.</summary>
[Flags]
public enum QueueAccessPermissions {
    /// <summary>Nothing. A signature needs at least one permission.</summary>
    None = 0,

    /// <summary>Peek at messages and read the queue's metadata.</summary>
    Read = 1,

    /// <summary>Send messages.</summary>
    Add = 2,

    /// <summary>Update messages.</summary>
    Update = 4,

    /// <summary>Receive and delete messages.</summary>
    Process = 8,

    /// <summary>Every permission.</summary>
    All = Read | Add | Update | Process
}

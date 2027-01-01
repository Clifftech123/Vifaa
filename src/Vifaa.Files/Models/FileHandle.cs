namespace Vifaa.Files.Models;

/// <summary>A file or directory that an SMB client has open.</summary>
public class FileHandle {
    /// <summary>The id of the handle, to close it with.</summary>
    public string HandleId { get; set; } = string.Empty;

    /// <summary>The path of the open file or directory, inside the share.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>The IP address of the client.</summary>
    public string? ClientIp { get; set; }

    /// <summary>The name of the client machine or user, when the service knows it.</summary>
    public string? ClientName { get; set; }

    /// <summary>The id of the SMB session.</summary>
    public string? SessionId { get; set; }

    /// <summary>When the handle was opened.</summary>
    public DateTimeOffset OpenedOn { get; set; }

    /// <summary>When the client last reconnected with the handle.</summary>
    public DateTimeOffset? LastReconnectedOn { get; set; }
}

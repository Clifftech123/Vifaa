namespace Vifaa.WebPubSub.Models;

/// <summary>One client connection in a group.</summary>
public class WebPubSubGroupConnection {
    /// <summary>The identifier that the service gave the connection.</summary>
    public string ConnectionId { get; set; } = string.Empty;

    /// <summary>The user of the connection, or <c>null</c> when it has none.</summary>
    public string? UserId { get; set; }
}

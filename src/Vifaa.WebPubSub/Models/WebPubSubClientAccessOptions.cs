namespace Vifaa.WebPubSub.Models;

/// <summary>What a client may do once it connects with a client access address.</summary>
public class WebPubSubClientAccessOptions {
    /// <summary>
    /// The user the connection belongs to. Set it from the identity your application has verified, never from
    /// what the client says it is. The connection has no user when this is not set.
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// What the client may do on its own, such as <c>webpubsub.joinLeaveGroup.room1</c> or
    /// <c>webpubsub.sendToGroup.room1</c>. A role without a group name covers every group, so give the narrowest one.
    /// </summary>
    public IList<string> Roles { get; } = new List<string>();

    /// <summary>The groups the connection joins as soon as it connects.</summary>
    public IList<string> Groups { get; } = new List<string>();

    /// <summary>
    /// How long the address can be used to connect, from 1 minute to 365 days. The default is 1 hour. When the
    /// application signs in without an access key, the service counts whole minutes, so it can be up to a minute shorter.
    /// </summary>
    public TimeSpan ExpiresAfter { get; set; } = TimeSpan.FromHours(1);
}

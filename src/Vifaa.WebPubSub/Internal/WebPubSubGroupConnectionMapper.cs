namespace Vifaa.WebPubSub.Internal;

/// <summary>Turns SDK group members into Vifaa's type.</summary>
internal static class WebPubSubGroupConnectionMapper {
    internal static WebPubSubGroupConnection ToWebPubSubGroupConnection(WebPubSubGroupMember member) =>
        new() { ConnectionId = member.ConnectionId, UserId = member.UserId };
}

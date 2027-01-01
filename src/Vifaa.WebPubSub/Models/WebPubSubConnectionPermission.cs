namespace Vifaa.WebPubSub.Models;

/// <summary>What a connection may do in a group, beyond what its roles already allow.</summary>
public enum WebPubSubConnectionPermission {
    /// <summary>Send messages to the group.</summary>
    SendToGroup = 0,

    /// <summary>Join and leave the group.</summary>
    JoinLeaveGroup = 1
}

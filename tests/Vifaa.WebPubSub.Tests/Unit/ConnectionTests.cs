using System.Net;
using System.Text;

namespace Vifaa.WebPubSub.Tests.Unit;

/// <summary>Direct sends, existence checks, closing, bulk groups and permissions, against a fake service.</summary>
[Trait("Category", "Unit")]
public class ConnectionTests {
    private readonly FakeWebPubSub _service = new();

    [Fact]
    public async Task MessagesCanGoToAUserOrAConnection() {
        var client = _service.Client();

        await client.SendToUserAsync("ama", WebPubSubOutgoingMessage.FromText("hi"), filter: "'sales' in groups");
        await client.SendToConnectionAsync("c1", WebPubSubOutgoingMessage.FromText("hi"));
        await client.SendToAllAsync(WebPubSubOutgoingMessage.FromText("hi"), filter: "userId ne 'ama'");

        Assert.Equal(["/api/hubs/chat/users/ama/:send", "/api/hubs/chat/connections/c1/:send", "/api/hubs/chat/:send"],
            _service.Requests.Select(request => request.Path));
        Assert.Contains("filter=%27sales%27%20in%20groups", _service.Requests[0].Query);
        Assert.Contains("filter=userId%20ne%20%27ama%27", _service.Requests[2].Query);
        Assert.Equal("hi", Encoding.UTF8.GetString(_service.Requests[1].Body));
    }

    [Fact]
    public async Task ExistenceFollowsTheStatus() {
        _service.Respond = (request, _) => Task.FromResult(FakeWebPubSub.Response(
            request.RequestUri!.AbsolutePath.Contains("/groups/") ? HttpStatusCode.NotFound : HttpStatusCode.OK));
        var client = _service.Client();

        Assert.True(await client.UserExistsAsync("ama"));
        Assert.True(await client.ConnectionExistsAsync("c1"));
        Assert.False(await client.GroupExistsAsync("room"));
        Assert.All(_service.Requests, request => Assert.Equal("HEAD", request.Method));
    }

    [Fact]
    public async Task ClosingNamesTheTargetsReasonAndExclusions() {
        var client = _service.Client();

        await client.CloseConnectionAsync("c1", "signed out");
        await client.CloseUserConnectionsAsync("ama", ["c2"]);
        await client.CloseGroupConnectionsAsync("room");
        await client.CloseAllConnectionsAsync(reason: "maintenance");

        Assert.Equal([("DELETE", "/api/hubs/chat/connections/c1"), ("POST", "/api/hubs/chat/users/ama/:closeConnections"),
            ("POST", "/api/hubs/chat/groups/room/:closeConnections"), ("POST", "/api/hubs/chat/:closeConnections")],
            _service.Requests.Select(request => (request.Method, request.Path)));
        Assert.Contains("reason=signed%20out", _service.Requests[0].Query);
        Assert.Contains("excluded=c2", _service.Requests[1].Query);
    }

    [Fact]
    public async Task ConnectionsMoveBetweenGroupsByFilter() {
        var client = _service.Client();

        await client.AddConnectionsToGroupsAsync(["a", "b"], "userId eq 'ama'");
        await client.RemoveConnectionsFromGroupsAsync(["a"]);
        await client.AddConnectionsToGroupsAsync([]);

        Assert.Equal(["/api/hubs/chat/:addToGroups", "/api/hubs/chat/:removeFromGroups"], _service.Requests.Select(request => request.Path));
        var body = System.Text.Json.JsonDocument.Parse(_service.Requests[0].Body).RootElement;
        Assert.Equal(["a", "b"], body.GetProperty("groups").EnumerateArray().Select(group => group.GetString()));
        Assert.Equal("userId eq 'ama'", body.GetProperty("filter").GetString());
    }

    [Fact]
    public async Task PermissionsUseTheServiceNames() {
        var client = _service.Client();

        await client.GrantPermissionAsync("c1", WebPubSubConnectionPermission.SendToGroup, "room");
        await client.RevokePermissionAsync("c1", WebPubSubConnectionPermission.JoinLeaveGroup);
        Assert.True(await client.HasPermissionAsync("c1", WebPubSubConnectionPermission.SendToGroup, "room"));

        Assert.Equal([("PUT", "/api/hubs/chat/permissions/sendToGroup/connections/c1"),
            ("DELETE", "/api/hubs/chat/permissions/joinLeaveGroup/connections/c1"),
            ("HEAD", "/api/hubs/chat/permissions/sendToGroup/connections/c1")], _service.Requests.Select(request => (request.Method, request.Path)));
        Assert.Contains("targetName=room", _service.Requests[0].Query);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.GrantPermissionAsync("c1", (WebPubSubConnectionPermission)9));
    }

    [Fact]
    public async Task BadArgumentsSendNothing() {
        var client = _service.Client();

        await Assert.ThrowsAsync<ArgumentException>(() => client.SendToUserAsync(" ", WebPubSubOutgoingMessage.FromText("x")));
        await Assert.ThrowsAsync<ArgumentException>(() => client.SendToAllAsync(WebPubSubOutgoingMessage.FromText("x"), filter: " "));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.SendToConnectionAsync("c1", null!));
        Assert.Empty(_service.Requests);
    }
}

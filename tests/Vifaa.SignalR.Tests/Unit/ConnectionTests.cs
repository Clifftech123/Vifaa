namespace Vifaa.SignalR.Tests.Unit;

/// <summary>Connection-level operations: the real client and SDK against a fake service.</summary>
[Trait("Category", "Unit")]
public sealed class ConnectionTests : IDisposable {
    private readonly FakeSignalRService _service = new();
    private readonly SignalRMessagingClient _client;

    public ConnectionTests() =>
        _client = new(new SignalRMessagingOptions { HubName = "Chat", ConnectionString = _service.ConnectionString }, VifaaRetryOptions.None);

    public void Dispose() {
        _client.Dispose();
        _service.Dispose();
    }

    [Fact]
    public async Task MessagesCanGoToConnectionsAndLeaveSomeOut() {
        await _client.SendToConnectionAsync("c1", "changed", 1);
        await _client.SendToAllAsync("changed", 1, excludedConnectionIds: ["c2", "c3"]);
        await _client.SendToGroupAsync("sales", "changed", 1, excludedConnectionIds: ["c4"]);

        Assert.Equal("/api/hubs/chat/connections/c1/:send", _service.Requests[0].Path);
        Assert.Equal("/api/hubs/chat/:send", _service.Requests[1].Path);
        Assert.EndsWith("excluded=c2&excluded=c3", _service.Requests[1].Query);
        Assert.Contains("excluded=c4", _service.Requests[2].Query);
    }

    [Fact]
    public async Task SeveralConnectionsGetTheMessage() {
        await _client.SendToConnectionsAsync(["c1", "c2", "c1"], "changed", 1);
        await _client.SendToConnectionsAsync([], "changed", 1);

        var sentTo = string.Join(" ", _service.Requests.Select(request => request.Path + "?" + request.Query));
        Assert.Contains("c1", sentTo);
        Assert.Contains("c2", sentTo);
    }

    [Fact]
    public async Task ConnectionMembershipUsesTheConnectionRoutes() {
        _service.Answer = _ => (200, null);

        await _client.AddConnectionToGroupAsync("sales", "c1");
        await _client.RemoveConnectionFromGroupAsync("sales", "c1");
        await _client.RemoveConnectionFromAllGroupsAsync("c1");

        Assert.Equal([("PUT", "/api/hubs/chat/groups/sales/connections/c1"), ("DELETE", "/api/hubs/chat/groups/sales/connections/c1"),
            ("DELETE", "/api/hubs/chat/connections/c1/groups")], _service.Requests.Select(x => (x.Method, x.Path)));
    }

    [Fact]
    public async Task ExistenceAndClosingUseTheServiceAnswers() {
        _service.Answer = request => request.HttpMethod == "HEAD" && request.RawUrl!.Contains("/groups/") ? (404, "Warning.Group.NotExisted") : (200, null);

        Assert.True(await _client.ConnectionExistsAsync("c1"));
        Assert.False(await _client.GroupExistsAsync("sales"));
        await _client.CloseConnectionAsync("c1", "signed out");

        var close = _service.Requests[^1];
        Assert.Equal(("DELETE", "/api/hubs/chat/connections/c1"), (close.Method, close.Path));
        Assert.Contains("reason=signed%20out", close.Query);
    }

    [Fact]
    public async Task GroupConnectionsAreListed() {
        _service.Answer = _ => (200, null);
        _service.Body = _ => """{"value":[{"connectionId":"c1"},{"connectionId":"c2"}]}""";

        var ids = new List<string>();
        await foreach (var id in _client.GetGroupConnectionIdsAsync("sales")) ids.Add(id);

        Assert.Equal(["c1", "c2"], ids);
        Assert.Equal("/api/hubs/chat/groups/sales/connections", _service.Requests[0].Path);
    }

    [Fact]
    public async Task ConnectionIdsAreChecked() {
        await Assert.ThrowsAsync<ArgumentException>(() => _client.SendToConnectionAsync(" ", "changed", 1));
        await Assert.ThrowsAsync<ArgumentException>(() => _client.SendToAllAsync("changed", 1, excludedConnectionIds: [""]));
        Assert.Empty(_service.Requests);
    }
}

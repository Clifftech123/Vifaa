using System.Net;

namespace Vifaa.WebPubSub.Tests.Unit;

[Trait("Category", "Unit")]
public class MembershipTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly FakeWebPubSub _service = new();

    [Fact]
    public async Task EachChangeSendsOneRequestToTheRightAddress() {
        var (group, user, connection) = (_faker.Random.AlphaNumeric(8), _faker.Random.AlphaNumeric(8), _faker.Random.AlphaNumeric(20));
        var client = _service.Client();

        await client.AddUserToGroupAsync(group, user);
        await client.RemoveUserFromGroupAsync(group, user);
        await client.RemoveUserFromAllGroupsAsync(user);
        await client.AddConnectionToGroupAsync(group, connection);
        await client.RemoveConnectionFromGroupAsync(group, connection);
        await client.RemoveConnectionFromAllGroupsAsync(connection);

        const string hub = "/api/hubs/chat";
        Assert.Equal(
            [("PUT", $"{hub}/users/{user}/groups/{group}"),
             ("DELETE", $"{hub}/users/{user}/groups/{group}"),
             ("DELETE", $"{hub}/users/{user}/groups"),
             ("PUT", $"{hub}/groups/{group}/connections/{connection}"),
             ("DELETE", $"{hub}/groups/{group}/connections/{connection}"),
             ("DELETE", $"{hub}/connections/{connection}/groups")],
            _service.Requests.Select(request => (request.Method, request.Path)));
    }

    [Fact]
    public async Task ANameWithSpecialCharactersStaysOnePartOfTheAddress() {
        await _service.Client().AddUserToGroupAsync("room 1|a%", "auth0|abc");

        Assert.Equal("/api/hubs/chat/users/auth0%7Cabc/groups/room%201%7Ca%25", _service.Requests.Single().Path);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData("a/b")]
    [InlineData("a\\b")]
    [InlineData("a?b")]
    [InlineData("a#b")]
    public async Task ValuesThatWouldChangeTheRequestAreRejected(string value) {
        var client = _service.Client();
        Func<Task>[] calls = [
            () => client.AddUserToGroupAsync(value, "user"),
            () => client.AddUserToGroupAsync("room", value),
            () => client.RemoveUserFromGroupAsync(value, "user"),
            () => client.RemoveUserFromGroupAsync("room", value),
            () => client.RemoveUserFromAllGroupsAsync(value),
            () => client.AddConnectionToGroupAsync(value, "id"),
            () => client.AddConnectionToGroupAsync("room", value),
            () => client.RemoveConnectionFromGroupAsync(value, "id"),
            () => client.RemoveConnectionFromGroupAsync("room", value),
            () => client.RemoveConnectionFromAllGroupsAsync(value),
            () => client.SendToGroupAsync(value, WebPubSubOutgoingMessage.FromText("hi")),
        ];

        foreach (var call in calls)
            await Assert.ThrowsAsync<ArgumentException>(call);
        Assert.Throws<ArgumentException>(() => client.GetGroupConnectionsAsync(value));
        Assert.Empty(_service.Requests);
    }

    [Fact]
    public async Task MissingAndTooLongValuesAreRejected() {
        var client = _service.Client();

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.AddUserToGroupAsync(null!, "user"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => client.RemoveConnectionFromAllGroupsAsync(null!));
        await Assert.ThrowsAsync<ArgumentException>(() => client.AddUserToGroupAsync(new string('a', 1025), "user"));
        await client.AddUserToGroupAsync(new string('a', 1024), "user");

        Assert.Single(_service.Requests);
    }

    [Fact]
    public async Task ConnectionsOfAGroupAreReadPageByPageAndCanBeReadAgain() {
        _service.Respond = (request, _) => Task.FromResult(FakeWebPubSub.Response(HttpStatusCode.OK,
            request.RequestUri!.Query.Contains("page=2")
                ? """{"value":[{"connectionId":"c2"}]}"""
                : """{"value":[{"connectionId":"c1","userId":"ann"}],"nextLink":"https://contoso.webpubsub.azure.com/api/hubs/chat/groups/room/connections?page=2"}"""));
        var connections = _service.Client().GetGroupConnectionsAsync("room");

        var first = await ReadAsync(connections);
        var second = await ReadAsync(connections);

        Assert.Equal([("c1", "ann"), ("c2", null)], first);
        Assert.Equal(first, second);
        Assert.Equal(4, _service.Requests.Count);
        Assert.Equal("/api/hubs/chat/groups/room/connections", _service.Requests[0].Path);
    }

    [Fact]
    public async Task AnEmptyGroupHasNoConnections() {
        _service.Returns(HttpStatusCode.OK, """{"value":[]}""");

        Assert.Empty(await ReadAsync(_service.Client().GetGroupConnectionsAsync("room")));
    }

    private static async Task<List<(string, string?)>> ReadAsync(IAsyncEnumerable<WebPubSubGroupConnection> connections) {
        var result = new List<(string, string?)>();
        await foreach (var connection in connections)
            result.Add((connection.ConnectionId, connection.UserId));
        return result;
    }
}

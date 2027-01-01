using Bogus;

namespace Vifaa.SignalR.Tests.Unit;

/// <summary>The real client and the real SDK against a fake service.</summary>
[Trait("Category", "Unit")]
public sealed class RestRequestTests : IDisposable {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly FakeSignalRService _service = new();
    private readonly SignalRMessagingClient _client;

    public RestRequestTests() => _client = Client(VifaaRetryOptions.None);

    private SignalRMessagingClient Client(VifaaRetryOptions retry) =>
        new(new SignalRMessagingOptions { HubName = "Chat", ConnectionString = _service.ConnectionString }, retry);

    public void Dispose() {
        _client.Dispose();
        _service.Dispose();
    }

    [Fact]
    public async Task AMessageToAUserIsSentAsCamelCaseJson() {
        var userId = _faker.Random.Guid().ToString();

        await _client.SendToUserAsync(userId, "orderChanged", new { OrderId = 7 });

        var request = Assert.Single(_service.Requests);
        Assert.Equal(("POST", $"/api/hubs/chat/users/{userId}/:send"), (request.Method, request.Path));
        Assert.Contains("\"orderId\":7", request.Body);
        Assert.Contains("orderChanged", request.Body);
    }

    [Fact]
    public async Task SeveralTargetsGetOneRequestEach() {
        await _client.SendToUsersAsync(["ama", "kofi", "ama"], "changed", 1);
        await _client.SendToGroupsAsync(["sales", "support team"], "changed", 1);
        await _client.SendToAllAsync("changed", null);
        await _client.SendToUsersAsync([], "changed", 1);

        Assert.Equal(
            ["/api/hubs/chat/:send", "/api/hubs/chat/groups/sales/:send", "/api/hubs/chat/groups/support%20team/:send",
                "/api/hubs/chat/users/ama/:send", "/api/hubs/chat/users/kofi/:send"],
            _service.Requests.Select(x => x.Path).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task GroupMembershipUsesTheUserRoutes() {
        _service.Answer = _ => (200, null);

        await _client.AddUserToGroupAsync("sales", "ama");
        await _client.AddUserToGroupAsync("sales", "ama", TimeSpan.FromMinutes(1));
        await _client.RemoveUserFromGroupAsync("sales", "ama");
        await _client.RemoveUserFromAllGroupsAsync("ama");

        Assert.Equal(["PUT", "PUT", "DELETE", "DELETE"], _service.Requests.Select(x => x.Method));
        Assert.Contains("ttl=60", _service.Requests[1].Query);
        Assert.Equal("/api/hubs/chat/users/ama/groups", _service.Requests[3].Path);
    }

    [Fact]
    public async Task OnlyTheServicesOwnNotFoundCodeMeansNo() {
        _service.Answer = _ => (200, null);
        Assert.True(await _client.IsUserInGroupAsync("sales", "ama"));
        Assert.True(await _client.UserExistsAsync("ama"));

        _service.Answer = _ => (404, "Info.User.NotInGroup");
        Assert.False(await _client.IsUserInGroupAsync("sales", "ama"));
        _service.Answer = _ => (404, "Warning.User.NotExisted");
        Assert.False(await _client.UserExistsAsync("ama"));

        _service.Answer = _ => (404, null);
        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _client.IsUserInGroupAsync("sales", "ama"));
        Assert.Equal(404, error.StatusCode);
        await Assert.ThrowsAsync<AzureServiceException>(() => _client.UserExistsAsync("ama"));
    }

    [Theory]
    [InlineData(400, 400, null)]
    [InlineData(401, 401, "Unauthorized")]
    [InlineData(403, 403, null)]
    [InlineData(429, 429, null)]
    [InlineData(500, 500, null)]
    public async Task AFailedRequestIsReportedWithItsStatus(int answer, int status, string? errorCode) {
        _service.Answer = _ => (answer, null);

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _client.SendToGroupAsync("sales", "changed", 1));

        Assert.Equal((status, errorCode), (error.StatusCode, error.ErrorCode));
        Assert.DoesNotContain(_service.AccessKey, error.ToString());
    }

    [Fact]
    public async Task APassingFailureIsRetried() {
        var answers = new Queue<int>([503, 202]);
        _service.Answer = _ => (answers.Dequeue(), null);
        await using var client = Client(new VifaaRetryOptions { MaxRetryAttempts = 1, InitialDelay = TimeSpan.Zero, MaxDelay = TimeSpan.Zero });

        await client.SendToAllAsync("changed", 1);

        Assert.Equal(2, _service.Requests.Count);
    }

    [Fact]
    public async Task RetriesThatAllFailAreReported() {
        _service.Answer = _ => (503, null);
        await using var client = Client(new VifaaRetryOptions { MaxRetryAttempts = 2, InitialDelay = TimeSpan.Zero, MaxDelay = TimeSpan.Zero });

        await Assert.ThrowsAsync<AzureServiceException>(() => client.SendToAllAsync("changed", 1));

        Assert.Equal(3, _service.Requests.Count);
    }

    [Theory]
    [InlineData(int.MaxValue)]
    [InlineData(1000)]
    public async Task HugeRetrySettingsDoNotCrashAndTheWaitCanBeCancelled(int attempts) {
        _service.Answer = _ => (503, null);
        await using var client = Client(new VifaaRetryOptions { MaxRetryAttempts = attempts, InitialDelay = TimeSpan.FromDays(100), MaxDelay = TimeSpan.MaxValue });
        using var source = new CancellationTokenSource(TimeSpan.FromSeconds(1));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.SendToAllAsync("changed", 1, cancellationToken: source.Token));
    }

    [Fact]
    public async Task AServiceThatCannotBeReachedIsReportedWithStatusZero() {
        _service.Dispose();

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _client.SendToAllAsync("changed", 1));

        Assert.Equal(0, error.StatusCode);
    }

    [Fact]
    public async Task ANegotiationGivesAddressAndTokenButOnlyPrintsTheAddress() {
        var connection = await _client.NegotiateAsync("ama", TimeSpan.FromMinutes(5));

        Assert.Contains("hub=chat", connection.Url);
        Assert.Equal(3, connection.GetAccessToken().Split('.').Length);
        Assert.DoesNotContain(connection.GetAccessToken(), connection.ToString());
        Assert.DoesNotContain(connection.GetAccessToken(), System.Text.Json.JsonSerializer.Serialize(connection));
        Assert.Empty(_service.Requests);
    }

    [Fact]
    public async Task ACancelledCallStaysCancelled() {
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _client.SendToAllAsync("changed", 1, cancellationToken: cancelled.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _client.NegotiateAsync("ama", cancellationToken: cancelled.Token));
        Assert.Empty(_service.Requests);
    }
}

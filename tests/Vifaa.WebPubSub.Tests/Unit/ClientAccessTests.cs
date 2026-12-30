using System.Net;
using System.Text;
using System.Text.Json;
using Azure.Core;

namespace Vifaa.WebPubSub.Tests.Unit;

[Trait("Category", "Unit")]
public class ClientAccessTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly FakeWebPubSub _service = new();

    [Fact]
    public async Task WithAnAccessKeyTheAddressIsSignedLocally() {
        var user = _faker.Random.AlphaNumeric(10);
        var options = new WebPubSubClientAccessOptions { UserId = user, ExpiresAfter = TimeSpan.FromMinutes(10) };
        options.Roles.Add("webpubsub.sendToGroup.room");
        options.Groups.Add("room");

        var uri = (await _service.Client().GetClientAccessUriAsync(options)).GetUri();

        Assert.Equal(("wss", "/client/hubs/chat"), (uri.Scheme, uri.AbsolutePath));
        Assert.Empty(_service.Requests);
        var claims = Claims(uri);
        Assert.Equal(user, claims.GetProperty("sub").GetString());
        Assert.Contains("webpubsub.sendToGroup.room", claims.GetProperty("role").ToString());
        Assert.Contains("room", claims.GetProperty("webpubsub.group").ToString());
        Assert.InRange(claims.GetProperty("exp").GetInt64() - claims.GetProperty("iat").GetInt64(), 595, 605);
    }

    [Fact]
    public async Task WithoutOptionsTheAddressHasNoUserOrRolesAndLastsAnHour() {
        var claims = Claims((await _service.Client().GetClientAccessUriAsync()).GetUri());

        Assert.False(claims.TryGetProperty("sub", out _));
        Assert.False(claims.TryGetProperty("role", out _));
        Assert.InRange(claims.GetProperty("exp").GetInt64() - claims.GetProperty("iat").GetInt64(), 3595, 3605);
    }

    [Fact]
    public async Task WithAnIdentityTheServiceIsAskedForTheToken() {
        _service.Returns(HttpStatusCode.OK, """{"token":"issued-token"}""");

        var access = await _service.Client(credential: Credential()).GetClientAccessUriAsync(
            new WebPubSubClientAccessOptions { UserId = "ann" });

        Assert.Equal("wss://contoso.webpubsub.azure.com/client/hubs/chat?access_token=issued-token", access.GetUri().AbsoluteUri);
        var request = _service.Requests.Single();
        Assert.Equal("/api/hubs/chat/:generateToken", request.Path);
        Assert.Contains("userId=ann", request.Query);
    }

    [Fact]
    public async Task TheAddressDoesNotShowUpWhenTheObjectIsPrintedOrSerialized() {
        var access = await _service.Client().GetClientAccessUriAsync();

        Assert.DoesNotContain("access_token", access.ToString());
        Assert.Equal("{}", JsonSerializer.Serialize(access));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(366 * 24 * 60)]
    public async Task ALifetimeOutOfRangeIsRejected(int minutes) =>
        await Assert.ThrowsAsync<ArgumentException>(() => _service.Client().GetClientAccessUriAsync(
            new WebPubSubClientAccessOptions { ExpiresAfter = TimeSpan.FromMinutes(minutes) }));

    [Fact]
    public async Task BadUsersRolesAndGroupsAreRejected() {
        var client = _service.Client();
        var emptyRole = new WebPubSubClientAccessOptions();
        emptyRole.Roles.Add(" ");
        var slashGroup = new WebPubSubClientAccessOptions();
        slashGroup.Groups.Add("a/b");

        await Assert.ThrowsAsync<ArgumentException>(() => client.GetClientAccessUriAsync(new() { UserId = "" }));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetClientAccessUriAsync(new() { UserId = "a/b" }));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetClientAccessUriAsync(emptyRole));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetClientAccessUriAsync(slashGroup));
    }

    [Fact]
    public async Task CancellingStaysACancellationEvenWhenNothingIsSent() =>
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _service.Client().GetClientAccessUriAsync(cancellationToken: new CancellationToken(true)));

    [Theory]
    [InlineData("<html></html>")]
    [InlineData("{}")]
    public async Task AnAnswerThatHoldsNoTokenIsAServiceFailure(string body) {
        _service.Returns(HttpStatusCode.OK, body);

        await Assert.ThrowsAsync<AzureServiceException>(
            () => _service.Client(credential: Credential()).GetClientAccessUriAsync());
    }

    private static TokenCredential Credential() {
        var credential = new Mock<TokenCredential>();
        credential.Setup(x => x.GetTokenAsync(It.IsAny<TokenRequestContext>(), It.IsAny<CancellationToken>()))
            .Returns(new ValueTask<AccessToken>(new AccessToken("entra-token", DateTimeOffset.UtcNow.AddHours(1))));
        return credential.Object;
    }

    private static JsonElement Claims(Uri uri) {
        var payload = uri.Query.Split("access_token=")[1].Split('.')[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        return JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload))).RootElement;
    }
}

using System.Text.Json;
using Azure;
using Azure.Security.KeyVault.Secrets;
using Bogus;

namespace Vifaa.KeyVault.Tests.Unit;

/// <summary>The real client against a stand-in for the SDK's client. Nothing reaches Azure.</summary>
[Trait("Category", "Unit")]
public class SecretTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly Mock<SecretClient> _sdk = new();

    private KeyVaultSecretClient Client() => KeyVaultSecretClient.FromClient(_sdk.Object);

    private void Store(string value, string? version) {
        var properties = SecretModelFactory.SecretProperties(name: "password", version: "v2");
        _sdk.Setup(x => x.GetSecretAsync("password", version, default))
            .ReturnsAsync(Response.FromValue(SecretModelFactory.KeyVaultSecret(properties, value), Mock.Of<Response>()));
    }

    [Fact]
    public async Task TheValueIsReturnedOnlyWhenAskedFor() {
        var value = _faker.Internet.Password(32);
        Store(value, null);

        var secret = await Client().GetSecretAsync("password");

        Assert.Equal((value, "v2"), (secret.GetValue(), secret.Version));
        Assert.DoesNotContain(value, secret.ToString());
        Assert.DoesNotContain(value, JsonSerializer.Serialize(secret));
    }

    [Fact]
    public async Task AGivenVersionIsAskedFor() {
        Store("old", "v1");

        Assert.Equal("old", (await Client().GetSecretAsync("password", "v1")).GetValue());
    }

    [Fact]
    public async Task AMissingSecretIsNullOrThrows() {
        _sdk.Setup(x => x.GetSecretAsync("password", null, default))
            .ThrowsAsync(new RequestFailedException(404, "missing", "SecretNotFound", null));

        Assert.Null(await Client().GetSecretIfExistsAsync("password"));
        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().GetSecretAsync("password"));
        Assert.Equal((404, "SecretNotFound"), (error.StatusCode, error.ErrorCode));
    }

    [Theory]
    [InlineData("a/b", null)]
    [InlineData("..", null)]
    [InlineData("password", "../other")]
    public async Task NamesThatWouldChangeTheRequestAreRejected(string name, string? version) {
        await Assert.ThrowsAsync<ArgumentException>(() => Client().GetSecretAsync(name, version));

        _sdk.VerifyNoOtherCalls();
    }

    [Fact]
    public void RegistrationNeedsAnHttpsVault() {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentException>(() => services.AddVifaa().AddKeyVaultSecrets(
            options => options.VaultUri = new Uri("http://contoso.vault.azure.net")));

        services.AddVifaa().AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<IKeyVaultSecretClient>());
    }

    [Fact]
    public async Task VersionsAreListedWithoutValues() {
        var page = Page<SecretProperties>.FromValues(
            [SecretModelFactory.SecretProperties(name: "password", version: "v1"),
             SecretModelFactory.SecretProperties(name: "password", version: "v2")], null, Mock.Of<Response>());
        _sdk.Setup(x => x.GetPropertiesOfSecretVersionsAsync("password", It.IsAny<CancellationToken>()))
            .Returns(AsyncPageable<SecretProperties>.FromPages([page]));
        var versions = new List<string>();

        await foreach (var version in Client().GetSecretVersionsAsync("password"))
            versions.Add(version.Version);

        Assert.Equal(["v1", "v2"], versions);
    }

    [Fact]
    public async Task CancellingStaysACancellation() {
        _sdk.Setup(x => x.GetSecretAsync("password", null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TaskCanceledException());

        await Assert.ThrowsAsync<TaskCanceledException>(
            () => Client().GetSecretAsync("password", cancellationToken: new CancellationToken(true)));
    }

    [Fact]
    public async Task AWrongVaultAddressDoesNotLookLikeAMissingSecret() {
        _sdk.Setup(x => x.GetSecretAsync("password", null, default))
            .ThrowsAsync(new RequestFailedException(404, "no such page", null, null));

        await Assert.ThrowsAsync<AzureServiceException>(() => Client().GetSecretIfExistsAsync("password"));
    }

    [Fact]
    public async Task AFailedSignInIsAnAzureServiceException() {
        _sdk.Setup(x => x.GetSecretAsync("password", null, default))
            .ThrowsAsync(new Azure.Identity.AuthenticationFailedException("no identity"));

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => Client().GetSecretAsync("password"));

        Assert.Equal("AuthenticationFailed", error.ErrorCode);
    }
}

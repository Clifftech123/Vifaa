using System.Text.Json;
using Bogus;

namespace Vifaa.Functions.Tests.Unit;

/// <summary>Reading connections. Creating a client does no network work, so nothing reaches Azure.</summary>
[Trait("Category", "Unit")]
public class ConnectionTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };

    private static IConfiguration Settings(params (string Key, string Value)[] values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values.ToDictionary(x => x.Key, x => (string?)x.Value)).Build();

    private static FunctionsConnection Read(IConfiguration configuration, string name = "Bus") {
        FunctionsConnection? read = null;
        new ServiceCollection().AddVifaa().AddClientFromConnection(configuration, name, connection => {
            read = connection;
            return new object();
        });
        return read!;
    }

    private string ConnectionString() => $"AccountName=a;AccountKey={_faker.Random.AlphaNumeric(40)}";

    [Fact]
    public void AConnectionStringIsReadAndNeverShown() {
        var value = ConnectionString();

        var connection = Read(Settings(("Bus", value)));

        Assert.False(connection.IsIdentityBased);
        Assert.Equal((value, "Bus"), (connection.ConnectionString, connection.ToString()));
        Assert.DoesNotContain("AccountKey", JsonSerializer.Serialize(connection));
        var error = Assert.Throws<InvalidOperationException>(() => connection.GetSetting("serviceUri"));
        Assert.DoesNotContain(value, error.Message);
    }

    [Fact]
    public void WithoutACredentialSettingTheDefaultCredentialIsUsed() {
        var host = $"{_faker.Random.AlphaNumeric(8)}.servicebus.windows.net";

        var connection = Read(Settings(("Bus:fullyQualifiedNamespace", host)));

        Assert.IsType<DefaultAzureCredential>(connection.Credential);
        Assert.Equal(host, connection.GetSetting("FullyQualifiedNamespace"));
        Assert.Null(connection.ConnectionString);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("clientId", "11111111-2222-3333-4444-555555555555")]
    [InlineData("managedIdentityResourceId",
        "/subscriptions/s/resourceGroups/g/providers/Microsoft.ManagedIdentity/userAssignedIdentities/i")]
    public void ManagedIdentityIsUsedWhenAskedFor(string? key, string? value) {
        var values = new List<(string, string)> { ("Bus:credential", "managedidentity") };
        if (key != null) values.Add(($"Bus:{key}", value!));

        Assert.IsType<ManagedIdentityCredential>(Read(Settings(values.ToArray())).Credential);
    }

    [Theory]
    [InlineData("credential", "s3cret-kind", null, null)]
    [InlineData("clientId", "s3cret-id", null, null)]
    [InlineData("managedIdentityResourceId", "s3cret-id", null, null)]
    [InlineData("clientSecret", "s3cret", null, null)]
    [InlineData("tenantId", "s3cret", null, null)]
    [InlineData("credential", "managedidentity", "clientId", "")]
    [InlineData("credential", "managedidentity", "managedIdentityResourceId", "s3cret-id")]
    public void WrongIdentitySettingsFailWithoutShowingValues(string key, string value, string? key2, string? value2) {
        var values = new List<(string, string)> { ($"Bus:{key}", value) };
        if (key2 != null) values.Add(($"Bus:{key2}", value2!));

        var error = Assert.Throws<InvalidOperationException>(() => Read(Settings(values.ToArray())));

        Assert.Contains("Bus", error.Message);
        Assert.DoesNotContain("s3cret", error.Message);
    }

    [Fact]
    public void ClientIdAndResourceIdTogetherFail() => Assert.Throws<InvalidOperationException>(() => Read(Settings(
        ("Bus:credential", "managedidentity"), ("Bus:clientId", "a"), ("Bus:managedIdentityResourceId", "/subscriptions/s"))));

    [Fact]
    public void AMissingOrAmbiguousConnectionFails() {
        Assert.Throws<InvalidOperationException>(() => Read(Settings()));
        Assert.Throws<InvalidOperationException>(() => Read(Settings(("Bus", " "))));
        var error = Assert.Throws<InvalidOperationException>(
            () => Read(Settings(("Bus", "s3cret"), ("Bus:clientId", "a"))));
        Assert.DoesNotContain("s3cret", error.Message);
    }

    [Fact]
    public void AConnectionStringPassedAsTheNameIsNotShown() {
        var value = ConnectionString();

        var error = Assert.Throws<ArgumentException>(() => Read(Settings(), value));

        Assert.DoesNotContain(value, error.Message);
    }

    [Fact]
    public void ANameWithUnderscoresReadsTheSection() =>
        Assert.True(Read(Settings(("App:Bus:fullyQualifiedNamespace", "h")), "App__Bus").IsIdentityBased);

    [Fact]
    public void StorageAddressesFallBackToServiceUriAndTheSpecificOneWins() {
        var connection = Read(Settings(("Bus:serviceUri", "https://general.example"),
            ("Bus:blobServiceUri", "https://blob.example")));

        Assert.Equal("blob.example", connection.GetEndpoint("blobServiceUri").Host);
        Assert.Equal("general.example", connection.GetEndpoint("queueServiceUri").Host);
        Assert.Equal("general.example", connection.GetEndpoint().Host);
        Assert.Throws<InvalidOperationException>(() => connection.GetEndpoint("accountEndpoint"));
    }

    [Theory]
    [InlineData("http://a.example")]
    [InlineData("https://user:s3cret@a.example")]
    [InlineData("https://a.example?sig=s3cret")]
    [InlineData("s3cret")]
    public void UnsafeAddressesFailWithoutShowingThem(string address) {
        var connection = Read(Settings(("Bus:serviceUri", address)));

        var error = Assert.Throws<InvalidOperationException>(() => connection.GetEndpoint());

        Assert.DoesNotContain("s3cret", error.Message);
    }
}

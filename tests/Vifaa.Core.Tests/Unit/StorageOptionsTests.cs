using Bogus;

namespace Vifaa.Core.Tests.Unit;

[Trait("Category", "Unit")]
public class StorageOptionsTests {
    // A fixed seed, so every run uses the same made-up values.
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };

    private string AccountName() => _faker.Random.String2(12, "abcdefghijklmnopqrstuvwxyz0123456789");

    private string Secret() => Convert.ToBase64String(_faker.Random.Bytes(32));

    [Fact]
    public void TheFactoryMethodsKeepTheValuesAndAreValid() {
        var name = AccountName();
        var secret = Secret();

        var withKey = StorageOptions.CreateFromAccountKey(name, secret);
        var withToken = StorageOptions.CreateFromSasToken(name, secret);
        var withConnectionString = StorageOptions.CreateFromConnectionString(secret);

        Assert.Equal((name, secret), (withKey.AccountName, withKey.AccountKey));
        Assert.Equal((name, secret), (withToken.AccountName, withToken.SasToken));
        Assert.Equal(secret, withConnectionString.ConnectionString);
        withKey.Validate();
        withToken.Validate();
        withConnectionString.Validate();
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("Has-Capitals")]
    [InlineData("name.with.dots")]
    public void AnAccountNameAzureWouldRefuseIsRejected(string name) =>
        Assert.Throws<ArgumentException>(StorageOptions.CreateFromAccountKey(name, Secret()).Validate);

    [Fact]
    public void ExactlyOneOfAKeyAndATokenIsNeeded() {
        var neither = new StorageOptions { AccountName = AccountName() };
        var both = new StorageOptions { AccountName = AccountName(), AccountKey = Secret(), SasToken = Secret() };

        Assert.Throws<ArgumentException>(neither.Validate);
        Assert.Throws<ArgumentException>(both.Validate);
    }

    [Theory]
    [InlineData("http://example.invalid")]
    [InlineData("https://user:password@example.invalid")]
    [InlineData("https://example.invalid/?sig=secret")]
    public void AnUnsafeServiceAddressIsRejected(string address) {
        var options = StorageOptions.CreateFromAccountKey(AccountName(), Secret());
        options.ServiceUri = new Uri(address);

        Assert.Throws<ArgumentException>(options.Validate);
    }
}

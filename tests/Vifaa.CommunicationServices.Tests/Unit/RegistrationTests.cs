using Azure.Communication.Email;
using Azure.Communication.Sms;

namespace Vifaa.CommunicationServices.Tests.Unit;

[Trait("Category", "Unit")]
public class RegistrationTests {
    [Fact]
    public void BothClientsAreRegisteredFromAConnectionStringOrAnEndpoint() {
        var services = new ServiceCollection();
        services.AddVifaa()
            .AddCommunicationEmail(options => options.ConnectionString = FakeCommunication.ConnectionString)
            .AddCommunicationSms(options => options.Endpoint = new Uri("https://contoso.communication.azure.com"));
        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<ICommunicationEmailClient>());
        Assert.Same(provider.GetRequiredService<ICommunicationSmsClient>(), provider.GetRequiredService<ICommunicationSmsClient>());
    }

    [Fact]
    public void RegisteredSdkClientsAndFactoriesAreUsed() {
        var services = new ServiceCollection();
        services.AddSingleton(new EmailClient(FakeCommunication.ConnectionString));
        services.AddVifaa()
            .AddCommunicationEmail()
            .AddCommunicationSms(factory: _ => new SmsClient(FakeCommunication.ConnectionString));
        using var provider = services.BuildServiceProvider();

        Assert.IsType<CommunicationEmailClient>(provider.GetRequiredService<ICommunicationEmailClient>());
        Assert.IsType<CommunicationSmsClient>(provider.GetRequiredService<ICommunicationSmsClient>());
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("endpoint=https://contoso.communication.azure.com/;accesskey=YWJj", "https://contoso.communication.azure.com")]
    [InlineData(null, "http://contoso.communication.azure.com")]
    [InlineData(null, "https://user@contoso.communication.azure.com")]
    [InlineData(null, "https://contoso.communication.azure.com/emails")]
    [InlineData("secret-without-parts", null)]
    [InlineData("endpoint=https://contoso.communication.azure.com/", null)]
    [InlineData("endpoint=http://contoso.communication.azure.com/;accesskey=YWJj", null)]
    [InlineData("endpoint=https://contoso.communication.azure.com/;accesskey=not base64!", null)]
    public void WrongSettingsFailAtRegistrationWithoutRepeatingThem(string? connectionString, string? endpoint) {
        var uri = endpoint == null ? null : new Uri(endpoint);
        var builder = new ServiceCollection().AddVifaa();

        var errors = new[] {
            Assert.Throws<ArgumentException>(() => builder.AddCommunicationEmail(o => (o.ConnectionString, o.Endpoint) = (connectionString, uri))),
            Assert.Throws<ArgumentException>(() => builder.AddCommunicationSms(o => (o.ConnectionString, o.Endpoint) = (connectionString, uri)))
        };

        if (connectionString != null) Assert.All(errors, error => Assert.DoesNotContain(connectionString, error.Message));
    }

    [Fact]
    public void RegisteringWithNothingToConnectWithFails() {
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa().AddCommunicationEmail());
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa().AddCommunicationSms());
        Assert.Throws<ArgumentNullException>(() => CommunicationEmailClient.FromClient(null!));
        Assert.Throws<ArgumentNullException>(() => CommunicationSmsClient.FromClient(null!));
    }
}

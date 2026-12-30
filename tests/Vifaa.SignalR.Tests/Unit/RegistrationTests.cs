namespace Vifaa.SignalR.Tests.Unit;

[Trait("Category", "Unit")]
public class RegistrationTests {
    private const string ConnectionString = "Endpoint=https://contoso.service.signalr.net;AccessKey=0123456789012345678901234567890123456789012=;Version=1.0;";

    private static async Task<ISignalRMessagingClient> Resolve(Action<VifaaBuilder> register) {
        var services = new ServiceCollection();
        register(services.AddVifaa());
        await using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<ISignalRMessagingClient>();
    }

    [Fact]
    public async Task SettingsWithAConnectionStringOrAnAddressAreEnough() {
        Assert.IsType<SignalRMessagingClient>(await Resolve(vifaa => vifaa.AddSignalRMessaging(o => {
            o.HubName = "chat";
            o.ConnectionString = ConnectionString;
        })));
        Assert.IsType<SignalRMessagingClient>(await Resolve(vifaa => vifaa.AddSignalRMessaging(o => {
            o.HubName = "chat";
            o.Endpoint = new Uri("https://contoso.service.signalr.net");
        })));
    }

    [Fact]
    public async Task ARegisteredOrMadeSdkClientIsUsed() {
        var sdk = new Mock<ServiceManager>();
        await Resolve(vifaa => vifaa.AddSignalRMessaging(o => o.HubName = "chat", _ => sdk.Object));
        await Resolve(vifaa => {
            vifaa.Services.AddSingleton(sdk.Object);
            vifaa.AddSignalRMessaging(o => o.HubName = "chat");
        });
    }

    [Theory]
    [InlineData(null, ConnectionString, null)]
    [InlineData("1chat", ConnectionString, null)]
    [InlineData("chat/x", ConnectionString, null)]
    [InlineData("chat", null, null)]
    [InlineData("chat", "nonsense", null)]
    [InlineData("chat", "Endpoint=https://contoso.service.signalr.net", null)]
    [InlineData("chat", ConnectionString, "https://contoso.service.signalr.net")]
    [InlineData("chat", null, "http://contoso.service.signalr.net")]
    [InlineData("chat", null, "https://user@contoso.service.signalr.net")]
    public void WrongSettingsFailAtRegistration(string? hubName, string? connectionString, string? endpoint) {
        var builder = new ServiceCollection().AddVifaa();

        var error = Assert.ThrowsAny<ArgumentException>(() => builder.AddSignalRMessaging(o => {
            o.HubName = hubName;
            o.ConnectionString = connectionString;
            o.Endpoint = endpoint == null ? null : new Uri(endpoint);
        }));

        Assert.DoesNotContain("AccessKey=0", error.ToString());
    }
}

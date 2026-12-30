namespace Vifaa.NotificationHubs.Tests.Unit;

[Trait("Category", "Unit")]
public class RegistrationTests {
    private static void Register(IServiceCollection services, string? connectionString, string? hubName) =>
        services.AddVifaa().AddNotificationHubsPush(options => {
            options.ConnectionString = connectionString;
            options.HubName = hubName;
        });

    [Fact]
    public void SettingsRegisterTheClient() {
        var services = new ServiceCollection();
        Register(services, TestData.ConnectionString() + ";", "contoso-app");
        using var provider = services.BuildServiceProvider();

        Assert.IsType<NotificationHubsPushClient>(provider.GetRequiredService<INotificationHubsPushClient>());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("s3cret")]
    [InlineData("Endpoint=sb://contoso.servicebus.windows.net/;SharedAccessKeyName=a")]
    [InlineData("Endpoint=http://contoso/;SharedAccessKeyName=a;SharedAccessKey=s3cret")]
    [InlineData("Endpoint=sb://contoso/;SharedAccessKeyName=a;SharedAccessKey=s3cret;EntityPath=hub")]
    [InlineData("Endpoint=sb://contoso/;SharedAccessKeyName=a;SharedAccessKey=s3cret;SharedAccessKey=s3cret")]
    public void ABadConnectionStringFailsAtRegistrationWithoutBeingQuoted(string? connectionString) {
        var error = Assert.Throws<ArgumentException>(() => Register(new ServiceCollection(), connectionString, "hub"));

        Assert.DoesNotContain("s3cret", error.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("a/b")]
    [InlineData("..")]
    [InlineData("hub?x=1")]
    public void ABadHubNameFailsAtRegistration(string? hubName) =>
        Assert.Throws<ArgumentException>(() => Register(new ServiceCollection(), TestData.ConnectionString(), hubName));

    [Fact]
    public void ThereMustBeSomethingToConnectWith() {
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa().AddNotificationHubsPush());
        Assert.Throws<ArgumentNullException>(() => NotificationHubsPushClient.FromClient(null!));
        Assert.Throws<ArgumentNullException>(() => new NotificationHubsPushClient(null!));
    }

    [Fact]
    public async Task ARegisteredSdkClientIsUsed() {
        var hub = new FakeHub();
        var services = new ServiceCollection();
        services.AddVifaa().AddNotificationHubsPush(factory: _ => hub.SdkClient(TestData.ConnectionString()));
        using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<INotificationHubsPushClient>().SendNotificationAsync(TestData.Android(), ["red"]);

        Assert.Single(hub.Requests);
    }

    [Theory]
    [InlineData(1000, 0, 0)]
    [InlineData(int.MaxValue, 3600, 86400)]
    [InlineData(0, 1, 1)]
    public void RetryValuesOutsideTheSdkRangeDoNotCrash(int attempts, int delaySeconds, int maxSeconds) {
        var retry = new VifaaRetryOptions {
            MaxRetryAttempts = attempts,
            InitialDelay = TimeSpan.FromSeconds(delaySeconds),
            MaxDelay = TimeSpan.FromSeconds(maxSeconds)
        };
        var options = new NotificationHubsPushOptions { ConnectionString = TestData.ConnectionString(), HubName = "hub" };

        Assert.NotNull(new NotificationHubsPushClient(options, retry));
        Assert.NotNull(new NotificationHubsPushClient(options, VifaaRetryOptions.None));
    }
}

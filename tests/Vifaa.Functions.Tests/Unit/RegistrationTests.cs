using Bogus;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Hosting;
using Vifaa.Blobs;
using Vifaa.ServiceBus;

namespace Vifaa.Functions.Tests.Unit;

/// <summary>Registration with the real worker builder and the real service packages.</summary>
[Trait("Category", "Unit")]
public class RegistrationTests {
    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };

    private static FunctionsApplicationBuilder Builder(string key, string value) {
        var builder = FunctionsApplication.CreateBuilder([]);
        builder.Configuration[key] = value;
        return builder;
    }

    private static ServiceBusClient CreateBus(FunctionsConnection connection) => connection.IsIdentityBased
        ? new ServiceBusClient(connection.GetSetting("fullyQualifiedNamespace"), connection.Credential)
        : new ServiceBusClient(connection.ConnectionString);

    [Fact]
    public async Task TheServicePackageUsesTheClientAndTheContainerDisposesIt() {
        var builder = Builder("Bus:fullyQualifiedNamespace", $"{_faker.Random.AlphaNumeric(8)}.servicebus.windows.net");
        builder.Services.AddVifaa()
            .AddClientFromConnection(builder.Configuration, "Bus", CreateBus)
            .AddServiceBusMessaging();

        ServiceBusClient client;
        await using (var provider = builder.Services.BuildServiceProvider()) {
            Assert.NotNull(provider.GetRequiredService<IServiceBusMessagingClient>());
            client = provider.GetRequiredService<ServiceBusClient>();
            Assert.False(client.IsClosed);
        }

        Assert.True(client.IsClosed);
    }

    [Fact]
    public void AClientThatIsAlreadyRegisteredIsKept() {
        var services = new ServiceCollection();
        var mine = new object();
        services.AddSingleton(mine);
        var ran = false;

        services.AddVifaa().AddClientFromConnection<object>(new ConfigurationBuilder().Build(), "Missing",
            _ => { ran = true; return new object(); });

        Assert.False(ran);
        Assert.Same(mine, services.BuildServiceProvider().GetRequiredService<object>());
    }

    [Fact]
    public void AWrongSettingFailsDuringRegistration() {
        var builder = Builder("Bus:serviceUri", "https://a.example");

        Assert.Throws<InvalidOperationException>(() =>
            builder.Services.AddVifaa().AddClientFromConnection(builder.Configuration, "Bus", CreateBus));
    }

    [Fact]
    public void ACreateThatReturnsNothingFails() {
        var builder = Builder("Bus", "x");

        Assert.Throws<InvalidOperationException>(() =>
            builder.Services.AddVifaa().AddClientFromConnection<object>(builder.Configuration, "Bus", _ => null!));
    }

    [Fact]
    public void TheStorageConnectionReachesTheStoragePackages() {
        var value = $"DefaultEndpointsProtocol=https;AccountName=contoso;AccountKey={Convert.ToBase64String(_faker.Random.Bytes(32))}";
        var builder = Builder("Storage", value);

        builder.AddVifaa("Storage", options => options.Retry = VifaaRetryOptions.None).AddBlobStorage();

        using var provider = builder.Services.BuildServiceProvider();
        var options = provider.GetRequiredService<VifaaOptions>();
        Assert.Equal(value, options.Storage.ConnectionString);
        Assert.False(options.Retry.Enabled);
        Assert.NotNull(provider.GetRequiredService<IBlobStorageClient>());
    }

    [Fact]
    public void AnIdentityStorageConnectionIsRefusedBySharedSettings() {
        var builder = Builder("Storage:accountName", "contoso");

        var error = Assert.Throws<InvalidOperationException>(() => builder.AddVifaa("Storage"));

        Assert.Contains("AddClientFromConnection", error.Message);
    }
}

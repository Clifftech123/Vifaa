namespace Vifaa.ManagedRedis.Tests.Unit;

/// <summary>Adding the client to the services of an application.</summary>
[Trait("Category", "Unit")]
public class RegistrationTests {
    private readonly FakeRedis _redis = new();
    private readonly ServiceCollection _services = new();

    [Theory]
    [InlineData("contoso.eastus.redis.azure.net", null)]
    [InlineData(null, "contoso.eastus.redis.azure.net:10000,password=key")]
    public void SettingsGiveOneSharedClientWithoutConnecting(string? endpoint, string? connectionString) {
        _services.AddVifaa().AddManagedRedisCache(options => {
            options.Endpoint = endpoint;
            options.ConnectionString = connectionString;
        });
        using var provider = _services.BuildServiceProvider();

        Assert.Same(provider.GetRequiredService<IManagedRedisCacheClient>(), provider.GetRequiredService<IManagedRedisCacheClient>());
    }

    [Fact]
    public async Task ARegisteredConnectionWinsOverTheSettings() {
        _services.AddSingleton(_redis.Multiplexer.Object);
        _services.AddVifaa().AddManagedRedisCache(options => options.Endpoint = "contoso.eastus.redis.azure.net");
        await using var provider = _services.BuildServiceProvider();

        await provider.GetRequiredService<IManagedRedisCacheClient>().SetValueAsync("key", 1, TimeSpan.FromMinutes(1));

        Assert.Equal(["key"], _redis.Values.Keys);
    }

    [Fact]
    public async Task AFactoryCanMakeTheConnection() {
        _services.AddVifaa().AddManagedRedisCache(factory: _ => _redis.Multiplexer.Object);
        await using var provider = _services.BuildServiceProvider();

        Assert.False(await provider.GetRequiredService<IManagedRedisCacheClient>().ValueExistsAsync("key"));
    }

    [Fact]
    public void ThereMustBeAWayToConnect() {
        Assert.Throws<ArgumentException>(() => _services.AddVifaa().AddManagedRedisCache());
        Assert.Throws<ArgumentException>(() => _services.AddVifaa().AddManagedRedisCache(_ => { }));
        Assert.Throws<ArgumentNullException>(() => ManagedRedisCacheClient.FromClient(null!));
        Assert.Throws<ArgumentNullException>(() => new ManagedRedisCacheClient(options: null!));
        Assert.Throws<ArgumentNullException>(() => ManagedRedisCacheBuilderExtensions.AddManagedRedisCache(null!));
    }
}

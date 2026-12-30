using System.Net;
using StackExchange.Redis.Availability;
using Vifaa.ManagedRedis.Internal;

namespace Vifaa.ManagedRedis.Tests.Unit;

/// <summary>Turning settings into the configuration of StackExchange.Redis.</summary>
[Trait("Category", "Unit")]
public class ConfigurationTests {
    private static ConfigurationOptions Create(string? endpoint = null, string? connectionString = null, VifaaRetryOptions? retry = null) =>
        ManagedRedisConfigurationFactory.Create(
            new ManagedRedisCacheOptions { Endpoint = endpoint, ConnectionString = connectionString }, retry ?? VifaaRetryOptions.Default);

    [Theory]
    [InlineData("contoso.eastus.redis.azure.net", null, 10000)]
    [InlineData("contoso.eastus.redis.azure.net:10001", null, 10001)]
    [InlineData(null, "contoso.eastus.redis.azure.net,password=key", 10000)]
    [InlineData(null, "contoso.eastus.redis.azure.net:10001,password=key,abortConnect=False", 10001)]
    public void EveryConnectionUsesTls(string? endpoint, string? connectionString, int port) {
        var configuration = Create(endpoint, connectionString);

        Assert.Equal(new DnsEndPoint("contoso.eastus.redis.azure.net", port), Assert.Single(configuration.EndPoints));
        Assert.True(configuration.Ssl);
        Assert.Equal(RedisProtocol.Resp3, configuration.Protocol);
        Assert.True(configuration.AbortOnConnectFail);
        Assert.False(configuration.IncludeDetailInExceptions);
        Assert.Equal(connectionString == null ? null : "key", configuration.Password);
    }

    [Fact]
    public void APrivateHostNameUsesTlsToo() => Assert.True(Create(connectionString: "cache.contoso.internal,password=key").Ssl);

    [Theory]
    [InlineData(null, null)]
    [InlineData("contoso.eastus.redis.azure.net", "contoso.eastus.redis.azure.net,password=hunter2")]
    [InlineData("https://contoso.eastus.redis.azure.net", null)]
    [InlineData("contoso.eastus.redis.azure.net,ssl=false", null)]
    [InlineData("contoso.eastus.redis.azure.net:0", null)]
    [InlineData("contoso.eastus.redis.azure.net:65536", null)]
    [InlineData("10.0.0.4", null)]
    [InlineData(null, "contoso.eastus.redis.azure.net")]
    [InlineData(null, "password=hunter2")]
    [InlineData(null, "contoso.eastus.redis.azure.net,password=hunter2,hunter3=x")]
    [InlineData(null, "contoso.eastus.redis.azure.net,password=hunter2,ssl=false")]
    [InlineData(null, "contoso.eastus.redis.azure.net,password=hunter2,defaultDatabase=1")]
    public void InvalidSettingsAreRefusedWithoutShowingThem(string? endpoint, string? connectionString) {
        var options = new ManagedRedisCacheOptions { Endpoint = endpoint, ConnectionString = connectionString };

        var error = Assert.ThrowsAny<ArgumentException>(options.Validate);

        Assert.DoesNotContain("hunter", error.ToString());
    }

    [Fact]
    public void RetrySettingsAreHandedToTheLibrary() {
        var configuration = Create("contoso.eastus.redis.azure.net", retry: new VifaaRetryOptions {
            MaxRetryAttempts = 4,
            InitialDelay = TimeSpan.FromMilliseconds(200),
            MaxDelay = TimeSpan.FromMilliseconds(300)
        });

        Assert.Equal(4, configuration.ConnectRetry);
        Assert.Equal(5, configuration.RetryPolicy!.MaxAttempts);
        Assert.Equal(TimeSpan.FromMilliseconds(200), configuration.RetryPolicy.RetryDelay);
        Assert.Equal(TimeSpan.FromMilliseconds(100), configuration.RetryPolicy.JitterMax);
    }

    [Fact]
    public void RetriesCanBeTurnedOff() =>
        Assert.Same(RetryPolicy.None, Create("contoso.eastus.redis.azure.net", retry: VifaaRetryOptions.None).RetryPolicy);

    [Fact]
    public void InvalidRetrySettingsAreRefused() => Assert.Throws<ArgumentException>(
        () => new ManagedRedisCacheClient(new ManagedRedisCacheOptions { Endpoint = "contoso.eastus.redis.azure.net" },
            new VifaaRetryOptions { MaxRetryAttempts = -1 }));
}

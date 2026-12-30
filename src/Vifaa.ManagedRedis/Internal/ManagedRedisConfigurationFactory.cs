using System.Net;
using System.Text.RegularExpressions;
using StackExchange.Redis.Configuration;

namespace Vifaa.ManagedRedis.Internal;

/// <summary>Builds the StackExchange.Redis configuration, and checks the settings while doing so.</summary>
internal static class ManagedRedisConfigurationFactory {
    // Every Azure Managed Redis instance listens on this port, with any clustering policy.
    private const int DefaultPort = 10000;

    internal static ConfigurationOptions Create(ManagedRedisCacheOptions options, VifaaRetryOptions retry) {
        if (string.IsNullOrWhiteSpace(options.Endpoint) == string.IsNullOrWhiteSpace(options.ConnectionString))
            throw new ArgumentException("Set either Endpoint or ConnectionString.");

        var configuration = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? FromEndpoint(options.Endpoint!)
            : FromConnectionString(options.ConnectionString!);

        configuration.Ssl = true;
        // The first connect reports its failure, and the next operation tries again. Once connected,
        // StackExchange.Redis reconnects by itself.
        configuration.AbortOnConnectFail = true;
        // Otherwise the messages of StackExchange.Redis contain cache keys, which can hold personal data.
        configuration.IncludeDetailInExceptions = false;
        ApplyRetry(configuration, retry);
        return configuration;
    }

    private static ConfigurationOptions FromEndpoint(string endpoint) {
        var match = Regex.Match(endpoint, @"\A([A-Za-z0-9.-]+)(?::([0-9]{1,5}))?\z");
        var port = match.Groups[2].Success ? int.Parse(match.Groups[2].Value) : DefaultPort;
        // An IP address is refused because the TLS certificate is issued for the host name.
        if (!match.Success || port < 1 || port > IPEndPoint.MaxPort || Uri.CheckHostName(match.Groups[1].Value) != UriHostNameType.Dns)
            throw new ArgumentException("Set Endpoint to the host name of the instance, such as 'contoso.eastus.redis.azure.net'.");

        // RESP3 uses one connection for each node, which can be signed in again without being dropped.
        var configuration = new ConfigurationOptions { Protocol = RedisProtocol.Resp3 };
        configuration.EndPoints.Add(new DnsEndPoint(match.Groups[1].Value, port));
        return configuration;
    }

    private static ConfigurationOptions FromConnectionString(string connectionString) {
        ConfigurationOptions configuration;
        try {
            configuration = ConfigurationOptions.Parse(connectionString);
        }
        // The inner error is left out, so that nothing from the connection string reaches a log.
        catch (Exception error) when (error is ArgumentException || error is FormatException || error is OverflowException) {
            throw new ArgumentException("ConnectionString is not valid. It needs the endpoint and a password.");
        }

        // The defaults follow the host name, so a private host name would otherwise get those of a plain Redis server.
        configuration.Defaults = new AzureManagedRedisOptionsProvider();
        if (configuration.EndPoints.Count == 0 || string.IsNullOrEmpty(configuration.Password))
            throw new ArgumentException("ConnectionString is not valid. It needs the endpoint and a password.");
        if (!configuration.Ssl)
            throw new ArgumentException("ConnectionString turns TLS off. Remove 'ssl=false'.");
        if (configuration.DefaultDatabase > 0)
            throw new ArgumentException("Azure Managed Redis has a single database. Remove 'defaultDatabase'.");

        for (var i = 0; i < configuration.EndPoints.Count; i++)
            configuration.EndPoints[i] = configuration.EndPoints[i] switch {
                DnsEndPoint { Port: 0 } host => new DnsEndPoint(host.Host, DefaultPort),
                IPEndPoint { Port: 0 } address => new IPEndPoint(address.Address, DefaultPort),
                var complete => complete
            };
        return configuration;
    }

    private static void ApplyRetry(ConfigurationOptions configuration, VifaaRetryOptions retry) {
        if (!retry.Enabled) {
            configuration.ConnectRetry = 1;
            configuration.RetryPolicy = RetryPolicy.None;
            return;
        }

        retry.Validate();
        configuration.ConnectRetry = Math.Max(1, retry.MaxRetryAttempts);
        // StackExchange.Redis waits the same time before each retry, plus a random part. MaxDelay limits the sum.
        var jitter = retry.MaxDelay - retry.InitialDelay;
        configuration.RetryPolicy = new RetryPolicy.Builder {
            MaxAttempts = retry.MaxRetryAttempts == int.MaxValue ? int.MaxValue : retry.MaxRetryAttempts + 1,
            RetryDelay = retry.InitialDelay,
            JitterMax = jitter < RetryPolicy.Default.JitterMax ? jitter : RetryPolicy.Default.JitterMax
        }.Create();
    }
}

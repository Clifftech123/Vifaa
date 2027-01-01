using Azure.Identity;

namespace Vifaa.ManagedRedis;

/// <summary>The <see cref="IManagedRedisCacheClient"/> implementation, built on StackExchange.Redis.</summary>
/// <remarks>
/// One instance is safe to share between threads and holds one connection, so register it as a singleton. The first
/// operation opens the connection. If that fails, the next operation tries again.
/// </remarks>
public partial class ManagedRedisCacheClient : IManagedRedisCacheClient, IAsyncDisposable, IDisposable {
    private readonly ManagedRedisConnection _connection;
    private readonly ManagedRedisValueCreator _valueCreator = new();

    /// <summary>
    /// Prepares a connection with the identity of the application, or with an access key. It always uses TLS, and
    /// works with every clustering policy.
    /// </summary>
    /// <param name="options">The instance to connect to.</param>
    /// <param name="retry">
    /// Retry settings for connecting and for commands that failed for a passing reason. The wait does not grow: it
    /// is the initial delay and up to half a second more, within the maximum delay. The defaults are used when this
    /// is null.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public ManagedRedisCacheClient(ManagedRedisCacheOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal ManagedRedisCacheClient(ManagedRedisCacheOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        var configuration = ManagedRedisConfigurationFactory.Create(options, retry ?? VifaaRetryOptions.Default);
        // A connection string holds an access key, which wins over an identity.
        var connector = new ManagedRedisConnector(configuration,
            string.IsNullOrWhiteSpace(options.ConnectionString) ? credential ?? new DefaultAzureCredential() : null);
        _connection = new ManagedRedisConnection(connector.ConnectAsync, multiplexer => multiplexer.GetDatabase().WithRetry(configuration.RetryPolicy));
    }

    internal ManagedRedisCacheClient(ManagedRedisConnection connection) => _connection = connection;

    /// <summary>
    /// Wraps a StackExchange.Redis connection that the application configured. It is not closed by this client.
    /// </summary>
    /// <param name="multiplexer">
    /// The open connection. Its own settings apply, including those for TLS, sign-in and timeouts. Vifaa does not
    /// repeat commands on it.
    /// </param>
    /// <returns>A client that sends its commands through <paramref name="multiplexer"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="multiplexer"/> is null.</exception>
    public static ManagedRedisCacheClient FromClient(IConnectionMultiplexer multiplexer) =>
        new(new ManagedRedisConnection(multiplexer ?? throw new ArgumentNullException(nameof(multiplexer))));

    /// <summary>Closes the connection, if this client opened it. Later operations throw <see cref="ObjectDisposedException"/>.</summary>
    /// <returns>A task that ends when the connection is closed.</returns>
    public async ValueTask DisposeAsync() {
        await _connection.DisposeAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Closes the connection, if this client opened it, and waits for that to finish. Prefer <see cref="DisposeAsync"/>.
    /// </summary>
    public void Dispose() {
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>Sends one command. Nothing is sent when <paramref name="cancellationToken"/> is cancelled before that.</summary>
    private Task<T> SendAsync<T>(Func<IDatabaseAsync, Task<T>> command, string failureMessage, CancellationToken cancellationToken) =>
        ManagedRedisRequestExecutor.ExecuteAsync(async () => {
            var database = await _connection.GetDatabaseAsync(cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            return await command(database).WaitForAsync(cancellationToken).ConfigureAwait(false);
        }, failureMessage, cancellationToken);

    // Runs a write and sets the expiration of its key in one transaction, so no key is left without one.
    private Task<T> WriteWithExpirationAsync<T>(string key, TimeSpan expiration, Func<IDatabaseAsync, Task<T>> write,
        ExpireWhen when, string failureMessage, CancellationToken cancellationToken) =>
        SendAsync(async database => {
            var transaction = database.CreateTransaction();
            var result = write(transaction);
            var expire = transaction.KeyExpireAsync(key, expiration, when);
            if (!await transaction.ExecuteAsync().ConfigureAwait(false))
                throw new RedisException("The transaction did not run.");
            await expire.ConfigureAwait(false);
            return await result.ConfigureAwait(false);
        }, failureMessage, cancellationToken);

    /// <summary>Returns the stored bytes, or <c>null</c> when the key is not in the cache. An empty value is not null.</summary>
    private async Task<byte[]?> ReadAsync(string key, CancellationToken cancellationToken) =>
        await SendAsync(database => database.StringGetAsync(key), "Failed to read from the cache.", cancellationToken).ConfigureAwait(false);

    private Task WriteAsync(string key, RedisValue value, TimeSpan expiration, CancellationToken cancellationToken) =>
        SendAsync(database => database.StringSetAsync(key, value, new Expiration(expiration), ValueCondition.Always),
            "Failed to write to the cache.", cancellationToken);
}

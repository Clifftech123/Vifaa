using Azure.Core;

namespace Vifaa.SignalR;

/// <summary>The <see cref="ISignalRMessagingClient"/> implementation, built on the official Azure SignalR management SDK.</summary>
/// <remarks>
/// <para>One instance works with one hub. It is safe to share between threads, so register it as a singleton.</para>
/// <para>It sets up the hub on first use and keeps it. Disposing it releases the hub.</para>
/// </remarks>
public partial class SignalRMessagingClient : ISignalRMessagingClient {
    private readonly ServiceManager _serviceManager;
    private readonly string _hubName;
    private readonly bool _ownsServiceManager;
    private readonly object _gate = new();
    private Task<ServiceHubContext>? _hub;
    private bool _disposed;

    /// <summary>Connects with a connection string, or with an address and the identity of the application.</summary>
    /// <param name="options">The hub and the service to connect to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public SignalRMessagingClient(SignalRMessagingOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal SignalRMessagingClient(SignalRMessagingOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        if (!options.HasConnection) throw new ArgumentException("Set either ConnectionString or Endpoint.", nameof(options));
        _hubName = options.HubName!;
        _serviceManager = SignalRServiceManagerFactory.Create(options, retry ?? VifaaRetryOptions.Default, credential);
        _ownsServiceManager = true;
    }

    private SignalRMessagingClient(ServiceManager serviceManager, string hubName) {
        _serviceManager = serviceManager ?? throw new ArgumentNullException(nameof(serviceManager));
        SignalRNames.RequireHubName(hubName);
        _hubName = hubName;
    }

    /// <summary>Wraps an Azure SDK client that the application configured. It is not disposed by this client.</summary>
    /// <param name="serviceManager">The configured Azure SDK client.</param>
    /// <param name="hubName">The hub the clients connect to.</param>
    /// <returns>A client that sends its requests through <paramref name="serviceManager"/>.</returns>
    /// <exception cref="ArgumentNullException">An argument is null.</exception>
    /// <exception cref="ArgumentException">The hub name is not valid.</exception>
    public static SignalRMessagingClient FromClient(ServiceManager serviceManager, string hubName) =>
        new(serviceManager, hubName);

    /// <summary>Releases what this client opened. It cannot be used afterwards.</summary>
    public async ValueTask DisposeAsync() {
        Task<ServiceHubContext>? hub;
        lock (_gate) {
            if (_disposed) return;
            _disposed = true;
            hub = _hub;
            _hub = null;
        }

        if (hub != null) await CloseAsync(hub).ConfigureAwait(false);
        if (_ownsServiceManager) _serviceManager.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases what this client opened and waits for that to finish. Prefer <see cref="DisposeAsync"/>.
    /// </summary>
    // The SDK resumes on the caller's context while it closes, so this runs on the thread pool to avoid a deadlock.
    public void Dispose() => Task.Run(() => DisposeAsync().AsTask()).GetAwaiter().GetResult();

    private static async Task CloseAsync(Task<ServiceHubContext> hub) {
        ServiceHubContext context;
        try {
            context = await hub.ConfigureAwait(false);
        }
        catch (Exception) {
            return; // It never opened, and the request that asked for it has reported why.
        }

        await context.DisposeAsync().ConfigureAwait(false);
    }

    // Setting up a hub is costly, so there is one for all requests. A failure is not kept.
    private Task<ServiceHubContext> GetHubAsync() {
        lock (_gate) {
            if (_disposed) throw new ObjectDisposedException(nameof(SignalRMessagingClient));
            if (_hub == null || _hub.IsFaulted || _hub.IsCanceled)
                // Every request shares it, so the cancellation of one caller must not cancel it.
                _hub = _serviceManager.CreateHubContextAsync(_hubName, CancellationToken.None);
            return _hub;
        }
    }

    private Task<T> UseHubAsync<T>(Func<ServiceHubContext, Task<T>> request, string failureMessage, CancellationToken cancellationToken) =>
        SignalRRequestExecutor.ExecuteAsync(async () => {
            cancellationToken.ThrowIfCancellationRequested();
            var hub = await GetHubAsync().ConfigureAwait(false);
            return await request(hub).ConfigureAwait(false);
        }, failureMessage, cancellationToken);

    private Task UseHubAsync(Func<ServiceHubContext, Task> request, string failureMessage, CancellationToken cancellationToken) =>
        UseHubAsync(async hub => {
            await request(hub).ConfigureAwait(false);
            return true;
        }, failureMessage, cancellationToken);
}

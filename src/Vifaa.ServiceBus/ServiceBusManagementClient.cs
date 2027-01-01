using Azure.Core;

namespace Vifaa.ServiceBus;

/// <summary>The <see cref="IServiceBusManagementClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>
/// <para>One instance is safe to share between threads, so register it as a singleton.</para>
/// <para>The class is split into one file per feature, such as <c>ServiceBusManagementClient.Queues.cs</c>.</para>
/// </remarks>
public partial class ServiceBusManagementClient : IServiceBusManagementClient {
    private readonly ServiceBusAdministrationClient _administrationClient;

    /// <summary>Connects with a connection string, or with a namespace and the identity of the application.</summary>
    /// <param name="options">The namespace to manage.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public ServiceBusManagementClient(ServiceBusManagementOptions options, VifaaRetryOptions? retry = null)
        : this(options, retry, null) {
    }

    // The credential comes from Vifaa.Identity, through the registration. Null means the default one.
    internal ServiceBusManagementClient(ServiceBusManagementOptions options, VifaaRetryOptions? retry, TokenCredential? credential) {
        if (options == null) throw new ArgumentNullException(nameof(options));
        options.Validate();
        var clientOptions = new ServiceBusAdministrationClientOptions();
        clientOptions.ApplyRetry(retry ?? VifaaRetryOptions.Default);
        _administrationClient = string.IsNullOrWhiteSpace(options.ConnectionString)
            ? new ServiceBusAdministrationClient(options.FullyQualifiedNamespace, credential ?? new DefaultAzureCredential(), clientOptions)
            : new ServiceBusAdministrationClient(options.ConnectionString, clientOptions);
    }

    private ServiceBusManagementClient(ServiceBusAdministrationClient administrationClient) =>
        _administrationClient = administrationClient ?? throw new ArgumentNullException(nameof(administrationClient));

    /// <summary>Wraps an Azure SDK client that the application configured.</summary>
    /// <param name="administrationClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="administrationClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="administrationClient"/> is null.</exception>
    public static ServiceBusManagementClient FromClient(ServiceBusAdministrationClient administrationClient) => new(administrationClient);

    private const string NotFound = nameof(ServiceBusFailureReason.MessagingEntityNotFound);
    private const string AlreadyExists = nameof(ServiceBusFailureReason.MessagingEntityAlreadyExists);

    private static async Task<T> SendAsync<T>(Func<Task<Azure.Response<T>>> request, string failure) =>
        (await ServiceBusRequestExecutor.ExecuteAsync(request, failure).ConfigureAwait(false)).Value;

    private static async Task<bool> DeleteIfExistsAsync(Func<Task<Azure.Response>> request, string failure) {
        try {
            await ServiceBusRequestExecutor.ExecuteAsync(request, failure).ConfigureAwait(false);
            return true;
        }
        catch (AzureServiceException error) when (error.ErrorCode == NotFound) {
            return false;
        }
    }

    private static async Task<bool> CreateIfNotExistsAsync<T>(Func<Task<Azure.Response<T>>> request, string failure) {
        try {
            await ServiceBusRequestExecutor.ExecuteAsync(request, failure).ConfigureAwait(false);
            return true;
        }
        catch (AzureServiceException error) when (error.ErrorCode == AlreadyExists) {
            return false;
        }
    }

    private static IAsyncEnumerable<T> StreamAsync<T>(Azure.AsyncPageable<T> source, string failure, CancellationToken cancellationToken) where T : notnull =>
        ServiceBusRequestExecutor.StreamAsync(source, failure, cancellationToken);
}

using Azure.Storage.Files.Shares;

namespace Vifaa.Files;

/// <summary>
/// Azure File Share Storage client implementation that wraps the Azure.Storage.Files.Shares SDK.
/// Provides simplified access to Azure File Share operations including shares, directories, and files.
/// <para>
/// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/files/storage-files-introduction">Azure Files Overview</see>
/// </para>
/// <para>
/// SDK Reference: <see href="https://learn.microsoft.com/en-us/dotnet/api/azure.storage.files.shares">Azure.Storage.Files.Shares Namespace</see>
/// </para>
/// </summary>

public partial class FileShareClient : IFileShareClient {
    private readonly ShareServiceClient _shareServiceClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileShareClient"/> class.
    /// <para>
    /// Supports multiple authentication methods:
    /// - Connection string (recommended for development)
    /// - Trusted HTTPS service URI with account credentials
    /// - Account name and key (for explicit credential scenarios)
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/files/storage-how-to-use-files-dotnet">Use Azure Files with .NET</see>
    /// </para>
    /// </summary>
    /// <param name="options">Configuration options for connecting to Azure File Share Storage.</param>
    /// <param name="retry">Optional. Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when required options are invalid or missing.</exception>
    public FileShareClient(StorageOptions options, VifaaRetryOptions retry = null) {
        _shareServiceClient = StorageClientFactory.Create(StorageService.File, options, retry, new ShareClientOptions(),
            fromConnectionString: static (connectionString, clientOptions) => new ShareServiceClient(connectionString, clientOptions),
            fromSasToken: static (endpoint, sasCredential, clientOptions) => new ShareServiceClient(endpoint, sasCredential, clientOptions),
            fromAccountKey: static (endpoint, accountName, accountKey, clientOptions) =>
                new ShareServiceClient(endpoint, new Azure.Storage.StorageSharedKeyCredential(accountName, accountKey), clientOptions));
    }

    /// <summary>Use an SDK client configured by the application, including managed identity.</summary>
    public static FileShareClient FromClient(ShareServiceClient client) => new FileShareClient(client);

    private FileShareClient(ShareServiceClient client) {
        _shareServiceClient = client ?? throw new ArgumentNullException(nameof(client));

    }

    /// <summary>
    /// Disposes the resources used by this client.
    /// <para>
    /// Note: The underlying ShareServiceClient does not implement IDisposable,
    /// so this method is a no-op included to satisfy the IDisposable interface requirement.
    /// </para>
    /// </summary>
    public void Dispose() {
        // ShareServiceClient doesn't implement IDisposable, so nothing to dispose
    }
}

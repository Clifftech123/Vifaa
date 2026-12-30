using Azure.Storage;

namespace Vifaa.Files;

/// <summary>The <see cref="IFileStorageClient"/> implementation, built on the official Azure SDK.</summary>
/// <remarks>
/// <para>One instance is safe to share between threads, so register it as a singleton.</para>
/// <para>The class is split into one file per feature.</para>
/// </remarks>
public partial class FileStorageClient : IFileStorageClient {
    private readonly ShareServiceClient _serviceClient;

    /// <summary>Connects with a connection string, an account key or a SAS token.</summary>
    /// <param name="options">The storage account to connect to.</param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public FileStorageClient(StorageOptions options, VifaaRetryOptions? retry = null) {
        _serviceClient = StorageClientFactory.Create(StorageService.File, options, retry, new ShareClientOptions(),
            fromConnectionString: static (connectionString, clientOptions) => new ShareServiceClient(connectionString, clientOptions),
            fromSasToken: static (endpoint, sasCredential, clientOptions) => new ShareServiceClient(endpoint, sasCredential, clientOptions),
            fromAccountKey: static (endpoint, accountName, accountKey, clientOptions) =>
                new ShareServiceClient(endpoint, new StorageSharedKeyCredential(accountName, accountKey), clientOptions));
    }

    private FileStorageClient(ShareServiceClient serviceClient) =>
        _serviceClient = serviceClient ?? throw new ArgumentNullException(nameof(serviceClient));

    /// <summary>Wraps an Azure SDK client that the application configured, for example with managed identity.</summary>
    /// <param name="serviceClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="serviceClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="serviceClient"/> is null.</exception>
    public static FileStorageClient FromClient(ShareServiceClient serviceClient) => new FileStorageClient(serviceClient);

    // Every method gets its SDK client through these, so names and paths are checked the same way everywhere.
    private ShareClient GetShare(string shareName) {
        Guard.ResourceName(shareName, nameof(shareName));
        return _serviceClient.GetShareClient(shareName);
    }

    private ShareDirectoryClient GetDirectory(string shareName, string directoryPath) {
        var share = GetShare(shareName);
        Guard.SharePath(directoryPath, nameof(directoryPath));
        return share.GetDirectoryClient(string.Join("/", Split(directoryPath)));
    }

    private ShareFileClient GetFile(string shareName, string filePath) {
        var share = GetShare(shareName);
        Guard.SharePath(filePath, nameof(filePath));
        var segments = Split(filePath);
        var directory = segments.Length == 1
            ? share.GetRootDirectoryClient()
            : share.GetDirectoryClient(string.Join("/", segments.Take(segments.Length - 1)));
        return directory.GetFileClient(segments[segments.Length - 1]);
    }

    private static string[] Split(string path) => path.Split('/', '\\');
}

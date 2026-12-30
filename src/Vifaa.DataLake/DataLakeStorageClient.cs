using Azure.Core;
using Azure.Storage;

namespace Vifaa.DataLake;

/// <summary>The <see cref="IDataLakeStorageClient"/> implementation, built on the official <c>Azure.Storage.Files.DataLake</c> SDK.</summary>
/// <remarks>
/// <para>One instance is safe to share between threads, so register it as a singleton.</para>
/// <para>The class is split into one file per feature, such as <c>DataLakeStorageClient.Uploads.cs</c>.</para>
/// </remarks>
public partial class DataLakeStorageClient : IDataLakeStorageClient {
    private const string PathNotFound = "PathNotFound";

    private readonly DataLakeServiceClient _serviceClient;

    /// <summary>Connects with a connection string, an account key or a SAS token.</summary>
    /// <param name="options">
    /// The storage account to connect to. A <see cref="StorageOptions.ServiceUri"/> can be the <c>dfs</c> or the
    /// <c>blob</c> address of the account.
    /// </param>
    /// <param name="retry">Retry settings. The defaults are used when this is null.</param>
    /// <exception cref="ArgumentException">The settings are incomplete or invalid.</exception>
    public DataLakeStorageClient(StorageOptions options, VifaaRetryOptions? retry = null) {
        // The SDK uses both addresses of the account, and works out one from the other. A connection string
        // only holds the blob address, so start from that one here as well.
        _serviceClient = StorageClientFactory.Create(StorageService.Blob, options, retry, new DataLakeClientOptions(),
            fromConnectionString: static (connectionString, clientOptions) => new DataLakeServiceClient(connectionString, clientOptions),
            fromSasToken: static (endpoint, sasCredential, clientOptions) => new DataLakeServiceClient(endpoint, sasCredential, clientOptions),
            fromAccountKey: static (endpoint, accountName, accountKey, clientOptions) =>
                new DataLakeServiceClient(endpoint, new StorageSharedKeyCredential(accountName, accountKey), clientOptions));
    }

    private DataLakeStorageClient(DataLakeServiceClient serviceClient) =>
        _serviceClient = serviceClient ?? throw new ArgumentNullException(nameof(serviceClient));

    // Used by the registration, for an account name without a secret and a credential from Vifaa.Identity.
    internal static DataLakeStorageClient FromCredential(StorageOptions options, VifaaRetryOptions? retry, TokenCredential credential) =>
        new(StorageClientFactory.CreateWithCredential(StorageService.Blob, options, retry, credential, new DataLakeClientOptions(),
            static (endpoint, tokenCredential, clientOptions) => new DataLakeServiceClient(endpoint, tokenCredential, clientOptions)));

    /// <summary>Wraps an Azure SDK client that the application configured, for example with managed identity.</summary>
    /// <param name="serviceClient">The configured Azure SDK client.</param>
    /// <returns>A client that sends its requests through <paramref name="serviceClient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="serviceClient"/> is null.</exception>
    public static DataLakeStorageClient FromClient(DataLakeServiceClient serviceClient) => new DataLakeStorageClient(serviceClient);

    // Every method gets its SDK client through these, so names and paths are checked the same way everywhere.
    private DataLakeFileSystemClient GetFileSystem(string fileSystemName) {
        // Azure creates these file systems itself, and their names do not follow the usual rules.
        if (fileSystemName != "$web" && fileSystemName != "$logs")
            Guard.ResourceName(fileSystemName, nameof(fileSystemName));
        return _serviceClient.GetFileSystemClient(fileSystemName);
    }

    private DataLakeDirectoryClient GetDirectory(string fileSystemName, string path, string name) {
        var fileSystem = GetFileSystem(fileSystemName);
        CheckPath(path, name);
        return fileSystem.GetDirectoryClient(path);
    }

    private DataLakeFileClient GetFile(string fileSystemName, string path, string name) {
        var fileSystem = GetFileSystem(fileSystemName);
        CheckPath(path, name);
        return fileSystem.GetFileClient(path);
    }

    // Without this, a path could climb out of its directory, or silently mean another one: the Azure SDK drops
    // a slash at either end.
    private static void CheckPath(string path, string name) {
        Guard.NotBlank(path, name);
        if (path.Contains('\\'))
            throw new ArgumentException("Use / between the parts of a path, not a backslash.", name);
        foreach (var part in path.Split('/'))
            if (part.Length == 0 || part == "." || part == "..")
                throw new ArgumentException("A path cannot start or end with a slash, or have an empty, '.' or '..' part.", name);
    }
}

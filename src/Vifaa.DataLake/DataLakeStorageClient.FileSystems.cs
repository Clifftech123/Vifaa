namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    /// <summary>
    /// The <see cref="GetFileSystemsAsync"/> operation returns an async sequence of the names of the file
    /// systems in the storage account. A file system is the same thing as a blob container. Use <c>await
    /// foreach</c>. Errors are thrown while you read, not when you call.
    /// </summary>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of the file system names, fetched from Azure page by page as you
    /// read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    public IAsyncEnumerable<string> GetFileSystemsAsync(CancellationToken cancellationToken = default) =>
        StorageRequestExecutor.StreamAsync(
            _serviceClient.GetFileSystemsAsync(cancellationToken: cancellationToken),
            fileSystem => fileSystem.Name,
            "Failed to list file systems.",
            cancellationToken);

    /// <summary>
    /// The <see cref="CreateFileSystemIfNotExistsAsync"/> operation creates a private file system, if it does
    /// not already exist.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file system was created; <c>false</c> if it already
    /// existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> CreateFileSystemIfNotExistsAsync(string fileSystemName, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => fileSystem.CreateIfNotExistsAsync(cancellationToken: cancellationToken),
            $"Failed to create file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return response != null;
    }

    /// <summary>
    /// The <see cref="DeleteFileSystemAsync"/> operation deletes a file system and everything in it, if the
    /// file system exists. Azure can take a while to finish. Until then, a file system with the same name
    /// cannot be created.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file system was deleted; <c>false</c> if it did not
    /// exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> DeleteFileSystemAsync(string fileSystemName, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => fileSystem.DeleteIfExistsAsync(cancellationToken: cancellationToken),
            $"Failed to delete file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <summary>
    /// The <see cref="FileSystemExistsAsync"/> operation checks whether a file system exists.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file system exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> FileSystemExistsAsync(string fileSystemName, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => fileSystem.ExistsAsync(cancellationToken),
            $"Failed to check whether file system '{fileSystemName}' exists.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }
}

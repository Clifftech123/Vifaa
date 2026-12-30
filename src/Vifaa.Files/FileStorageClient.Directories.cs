namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <summary>
    /// The <see cref="CreateDirectoryIfNotExistsAsync"/> operation creates a directory, and any directory above
    /// it that is missing.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the share, such as <c>reports/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory was created; <c>false</c> if it already
    /// existed.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> CreateDirectoryIfNotExistsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        Guard.SharePath(directoryPath, nameof(directoryPath));
        return await CreateDirectoriesAsync(share, Split(directoryPath), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="DeleteDirectoryAsync"/> operation deletes an empty directory, if it exists. Azure refuses
    /// to delete a directory that still has something in it.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the share, such as <c>reports/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory was deleted; <c>false</c> if it did not exist.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> DeleteDirectoryAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(shareName, directoryPath);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => directory.DeleteIfExistsAsync(cancellationToken: cancellationToken),
            $"Failed to delete directory '{directoryPath}' from share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <summary>
    /// The <see cref="DirectoryExistsAsync"/> operation checks whether a directory exists.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the share, such as <c>reports/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory exists; otherwise <c>false</c>.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> DirectoryExistsAsync(string shareName, string directoryPath, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(shareName, directoryPath);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => directory.ExistsAsync(cancellationToken),
            $"Failed to check whether directory '{directoryPath}' exists in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <summary>
    /// The <see cref="GetFilesAndDirectoriesAsync"/> operation returns an async sequence of the files and
    /// directories directly inside one directory.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// Optional. The directory to read. The top of the share is read when this is not set.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="FileStorageItem"/> values, fetched page by page as
    /// you read them.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name, key or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public IAsyncEnumerable<FileStorageItem> GetFilesAndDirectoriesAsync(string shareName, string? directoryPath = null, CancellationToken cancellationToken = default) {
        var share = GetShare(shareName);
        var atRoot = string.IsNullOrEmpty(directoryPath);
        var directory = atRoot ? share.GetRootDirectoryClient() : GetDirectory(shareName, directoryPath!);
        var parent = atRoot ? "" : string.Join("/", Split(directoryPath!)) + "/";
        return StorageRequestExecutor.StreamAsync(
            directory.GetFilesAndDirectoriesAsync(cancellationToken: cancellationToken),
            item => FileStorageItemMapper.ToFileStorageItem(item, parent),
            $"Failed to list files and directories in share '{shareName}'.",
            cancellationToken);
    }

    // Azure creates one level at a time. The result says whether the last one was new.
    private static async Task<bool> CreateDirectoriesAsync(ShareClient share, string[] segments, CancellationToken cancellationToken) {
        var created = false;
        for (var depth = 1; depth <= segments.Length; depth++) {
            var path = string.Join("/", segments.Take(depth));
            var directory = share.GetDirectoryClient(path);
            var response = await StorageRequestExecutor.ExecuteAsync(
                () => directory.CreateIfNotExistsAsync(cancellationToken: cancellationToken),
                $"Failed to create directory '{path}'.", cancellationToken).ConfigureAwait(false);
            created = response != null;
        }
        return created;
    }
}

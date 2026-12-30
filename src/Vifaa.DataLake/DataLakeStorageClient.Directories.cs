namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    /// <summary>
    /// The <see cref="CreateDirectoryIfNotExistsAsync"/> operation creates a directory, and any directory above
    /// it that is missing. Uploading a file also creates the directories in its path, so this is only needed
    /// for an empty directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory was created; <c>false</c> if the path was
    /// already taken.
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
    public async Task<bool> CreateDirectoryIfNotExistsAsync(string fileSystemName, string directoryPath, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(fileSystemName, directoryPath, nameof(directoryPath));
        return await CreateDirectoryAsync(directory, $"Failed to create directory '{directoryPath}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The <see cref="DirectoryExistsAsync"/> operation checks whether a directory exists. A file at the path
    /// does not count.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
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
    /// A name or path is empty or not one that Azure accepts.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<bool> DirectoryExistsAsync(string fileSystemName, string directoryPath, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(fileSystemName, directoryPath, nameof(directoryPath));
        var properties = await GetPropertiesOrNullAsync(directory,
            $"Failed to check whether directory '{directoryPath}' exists in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return properties != null && properties.IsDirectory;
    }

    /// <summary>
    /// The <see cref="DeleteDirectoryAsync"/> operation deletes a directory and everything in it, if the
    /// directory exists. A file at the path is left alone. A large directory can take several requests, which are
    /// sent for you.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the directory was deleted; <c>false</c> if there was no
    /// directory at the path.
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
    public async Task<bool> DeleteDirectoryAsync(string fileSystemName, string directoryPath, CancellationToken cancellationToken = default) {
        var directory = GetDirectory(fileSystemName, directoryPath, nameof(directoryPath));
        return await DeleteAsync(directory, isDirectory: true, () => directory.DeleteIfExistsAsync(cancellationToken: cancellationToken),
            $"Failed to delete directory '{directoryPath}' from file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    private static async Task<bool> CreateDirectoryAsync(DataLakeDirectoryClient directory, string failure, CancellationToken cancellationToken) {
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => directory.CreateIfNotExistsAsync(cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        return response != null;
    }
}

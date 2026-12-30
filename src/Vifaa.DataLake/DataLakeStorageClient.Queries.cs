namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    /// <summary>
    /// The <see cref="GetPathsAsync"/> operation returns an async sequence of the files and directories in a
    /// directory. Use <c>await foreach</c>. Errors are thrown while you read, not when you call. That includes
    /// a directory that does not exist, which is not the same as an empty one.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// Optional. The directory to read, such as <c>raw/2026</c>. The top of the file system is read when this
    /// is not set.
    /// </param>
    /// <param name="recursive">
    /// Whether to include everything in the directories below. The default is <c>false</c>, which returns only
    /// what is directly inside.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// An <see cref="IAsyncEnumerable{T}"/> of <see cref="DataLakePathItem"/> values, fetched from Azure page
    /// by page as you read them.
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
    public IAsyncEnumerable<DataLakePathItem> GetPathsAsync(string fileSystemName, string? directoryPath = null, bool recursive = false, CancellationToken cancellationToken = default) {
        var fileSystem = GetFileSystem(fileSystemName);
        var atTop = string.IsNullOrEmpty(directoryPath);
        if (!atTop) CheckPath(directoryPath!, nameof(directoryPath));

        var options = new DataLakeGetPathsOptions { Path = atTop ? null : directoryPath, Recursive = recursive };
        return StorageRequestExecutor.StreamAsync(
            fileSystem.GetPathsAsync(options, cancellationToken),
            DataLakePathItemMapper.ToDataLakePathItem,
            atTop ? $"Failed to list file system '{fileSystemName}'."
                : $"Failed to list directory '{directoryPath}' in file system '{fileSystemName}'.",
            cancellationToken);
    }

    /// <summary>
    /// The <see cref="FileExistsAsync"/> operation checks whether a file exists. A directory at the path does
    /// not count.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file exists; otherwise <c>false</c>.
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
    public async Task<bool> FileExistsAsync(string fileSystemName, string filePath, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        var properties = await GetPropertiesOrNullAsync(file,
            $"Failed to check whether file '{filePath}' exists in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return properties != null && !properties.IsDirectory;
    }

    /// <summary>
    /// The <see cref="GetFileDetailsAsync"/> operation reads the properties and metadata of a file, without its
    /// content. It throws if the file does not exist or the path is a directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeFileDetails"/> for the file.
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
    public async Task<DataLakeFileDetails> GetFileDetailsAsync(string fileSystemName, string filePath, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        var failure = $"Failed to get details of file '{filePath}' in file system '{fileSystemName}'.";
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => file.GetPropertiesAsync(cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        if (response.Value.IsDirectory)
            throw new AzureStorageException($"{failure} The path is a directory.", PathNotFound, 404);
        return DataLakeFileDetailsMapper.ToDataLakeFileDetails(response.Value, fileSystemName, filePath);
    }

    // A check for existence that also says what is there, for the price of one request.
    private static async Task<PathProperties?> GetPropertiesOrNullAsync(DataLakePathClient path, string failure, CancellationToken cancellationToken) {
        try {
            var response = await StorageRequestExecutor.ExecuteAsync(
                () => path.GetPropertiesAsync(cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);
            return response.Value;
        }
        catch (AzureStorageException error) when (IsMissingPath(error) || error.ErrorCode is "ContainerNotFound" or "FilesystemNotFound") {
            return null;
        }
    }
}

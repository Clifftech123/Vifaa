namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    /// <summary>
    /// The <see cref="RenameFileAsync"/> operation gives a file a new path in the same file system, in one
    /// step. Nothing is copied. Missing directories in the new path are created. It throws if the path is a
    /// directory.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="newFilePath">
    /// The new path of the file. It cannot contain a question mark.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a file that is already at the new path. The default is <c>false</c>, so the operation
    /// fails if the path is taken.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the file has its new path.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The new path is the same as the current path.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task RenameFileAsync(string fileSystemName, string filePath, string newFilePath, bool overwrite = false, CancellationToken cancellationToken = default) =>
        MoveAsync(GetFile(fileSystemName, filePath, nameof(filePath)), fileSystemName, filePath,
            fileSystemName, newFilePath, nameof(newFilePath), isDirectory: false, overwrite, cancellationToken);

    /// <summary>
    /// The <see cref="MoveFileAsync"/> operation moves a file to another file system in the same storage
    /// account, in one step. Nothing is copied. Missing directories at the destination are created. It throws if
    /// the path is a directory.
    /// </summary>
    /// <param name="sourceFileSystemName">
    /// The file system that holds the file.
    /// </param>
    /// <param name="sourceFilePath">
    /// The path of the file to move.
    /// </param>
    /// <param name="destinationFileSystemName">
    /// The file system to move to. It must exist.
    /// </param>
    /// <param name="destinationFilePath">
    /// The path of the file after the move. It cannot contain a question mark.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a file that is already at the new path. The default is <c>false</c>, so the operation
    /// fails if the path is taken.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the file is moved.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The destination is the same as the source.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task MoveFileAsync(string sourceFileSystemName, string sourceFilePath, string destinationFileSystemName, string destinationFilePath, bool overwrite = false, CancellationToken cancellationToken = default) =>
        MoveAsync(GetFile(sourceFileSystemName, sourceFilePath, nameof(sourceFilePath)), sourceFileSystemName, sourceFilePath,
            destinationFileSystemName, destinationFilePath, nameof(destinationFilePath), isDirectory: false, overwrite, cancellationToken);

    /// <summary>
    /// The <see cref="RenameDirectoryAsync"/> operation gives a directory, with everything in it, a new path in
    /// the same file system. It is one atomic step, however much the directory holds: readers see all of it at
    /// the old path or all of it at the new one. Missing directories in the new path are created. The operation
    /// fails if the new path is taken, or if there is a file at the current path.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="directoryPath">
    /// The path of the directory inside the file system, such as <c>raw/2026</c>.
    /// </param>
    /// <param name="newDirectoryPath">
    /// The new path of the directory. It cannot contain a question mark.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the directory has its new path.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The new path is the same as the current path.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task RenameDirectoryAsync(string fileSystemName, string directoryPath, string newDirectoryPath, CancellationToken cancellationToken = default) =>
        MoveAsync(GetFile(fileSystemName, directoryPath, nameof(directoryPath)), fileSystemName, directoryPath,
            fileSystemName, newDirectoryPath, nameof(newDirectoryPath), isDirectory: true, overwrite: false, cancellationToken);

    /// <summary>
    /// The <see cref="MoveDirectoryAsync"/> operation moves a directory, with everything in it, to another file
    /// system in the same storage account. It is one atomic step, however much the directory holds. Missing
    /// directories at the destination are created. The operation fails if the destination path is taken, or if there is a
    /// file at the source path.
    /// </summary>
    /// <param name="sourceFileSystemName">
    /// The file system that holds the directory.
    /// </param>
    /// <param name="sourceDirectoryPath">
    /// The path of the directory to move.
    /// </param>
    /// <param name="destinationFileSystemName">
    /// The file system to move to. It must exist.
    /// </param>
    /// <param name="destinationDirectoryPath">
    /// The path of the directory after the move. It cannot contain a question mark.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that completes when the directory is moved.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The destination is the same as the source.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public Task MoveDirectoryAsync(string sourceFileSystemName, string sourceDirectoryPath, string destinationFileSystemName, string destinationDirectoryPath, CancellationToken cancellationToken = default) =>
        MoveAsync(GetFile(sourceFileSystemName, sourceDirectoryPath, nameof(sourceDirectoryPath)), sourceFileSystemName, sourceDirectoryPath,
            destinationFileSystemName, destinationDirectoryPath, nameof(destinationDirectoryPath), isDirectory: true, overwrite: false, cancellationToken);

    // The source can be a file or a directory. The SDK renames both in the same way, so one client type serves for both.
    private async Task MoveAsync(DataLakeFileClient source, string sourceFileSystemName, string sourcePath,
        string destinationFileSystemName, string destinationPath, string destinationPathName, bool isDirectory, bool overwrite, CancellationToken cancellationToken) {
        _ = GetFile(destinationFileSystemName, destinationPath, destinationPathName);
        // The Azure SDK reads what follows a question mark as a query, so the path would end up shortened.
        if (destinationPath.Contains('?'))
            throw new ArgumentException("The new path cannot contain a question mark.", destinationPathName);
        if (sourceFileSystemName == destinationFileSystemName && sourcePath == destinationPath)
            throw new ArgumentException("The new path is the same as the current path.", destinationPathName);

        var failure = $"Failed to move '{sourceFileSystemName}/{sourcePath}' to '{destinationFileSystemName}/{destinationPath}'.";
        // Azure renames files and directories with the same request, so look at what is there first.
        var properties = await StorageRequestExecutor.ExecuteAsync(
            () => source.GetPropertiesAsync(cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        if (properties.Value.IsDirectory != isDirectory)
            throw new AzureStorageException($"{failure} The path is a {(isDirectory ? "file" : "directory")}.", PathNotFound, 404);

        var conditions = overwrite ? null : new DataLakeRequestConditions { IfNoneMatch = ETag.All };
        Task<Response<DataLakeFileClient>> RenameAsync() => StorageRequestExecutor.ExecuteAsync(
            () => source.RenameAsync(destinationPath, destinationFileSystemName, destinationConditions: conditions, cancellationToken: cancellationToken),
            failure, cancellationToken);

        Response<DataLakeFileClient> response;
        try {
            response = await RenameAsync().ConfigureAwait(false);
        }
        catch (AzureStorageException error) when (error.ErrorCode == "RenameDestinationParentPathNotFound" && destinationPath.Contains('/')) {
            // Unlike an upload, a rename does not create the directories above the new path.
            var parent = GetDirectory(destinationFileSystemName, destinationPath.Substring(0, destinationPath.LastIndexOf('/')), destinationPathName);
            await CreateDirectoryAsync(parent, failure, cancellationToken).ConfigureAwait(false);
            response = await RenameAsync().ConfigureAwait(false);
        }

        // Azure moves a directory in one step, or in batches when it cannot. The Azure SDK sends just the first batch.
        if (response.GetRawResponse().Headers.TryGetValue("x-ms-continuation", out var continuation) && !string.IsNullOrEmpty(continuation))
            throw new AzureStorageException($"{failure} Only part of the directory was moved. Check that the storage account has the hierarchical namespace enabled.");
    }
}

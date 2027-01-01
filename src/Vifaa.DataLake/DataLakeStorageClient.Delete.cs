namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    /// <summary>
    /// The <see cref="DeleteFileAsync"/> operation deletes a file, if it exists. A directory
    /// at the path is left alone.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="bool"/> that is <c>true</c> if the file was deleted; <c>false</c> if there was no file
    /// at the path.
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
    public async Task<bool> DeleteFileAsync(string fileSystemName, string filePath, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        return await DeleteAsync(file, isDirectory: false, () => file.DeleteIfExistsAsync(LeaseConditions.For(leaseId), cancellationToken),
            $"Failed to delete file '{filePath}' from file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    // Azure deletes files and directories with the same request, so look at what is there first.
    private static async Task<bool> DeleteAsync(DataLakePathClient path, bool isDirectory, Func<Task<Response<bool>>> delete,
        string failure, CancellationToken cancellationToken) {
        var properties = await GetPropertiesOrNullAsync(path, failure, cancellationToken).ConfigureAwait(false);
        if (properties == null || properties.IsDirectory != isDirectory) return false;

        var response = await StorageRequestExecutor.ExecuteAsync(delete, failure, cancellationToken).ConfigureAwait(false);
        return response.Value;
    }
}

namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <summary>
    /// The <see cref="CopyFileAsync"/> operation copies a file within the storage account, and waits until
    /// Azure has finished. Missing directories at the destination are created, and an existing file is
    /// replaced.
    /// </summary>
    /// <param name="sourceShareName">
    /// The share that holds the file.
    /// </param>
    /// <param name="sourceFilePath">
    /// The path of the file to copy.
    /// </param>
    /// <param name="destinationShareName">
    /// The share to copy to. It must exist.
    /// </param>
    /// <param name="destinationFilePath">
    /// The path of the copy.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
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
    public async Task CopyFileAsync(string sourceShareName, string sourceFilePath, string destinationShareName, string destinationFilePath, CancellationToken cancellationToken = default) {
        var source = GetFile(sourceShareName, sourceFilePath);
        var destination = GetFile(destinationShareName, destinationFilePath);
        // File names in Azure Files ignore case.
        if (sourceShareName == destinationShareName
            && string.Equals(string.Join("/", Split(sourceFilePath)), string.Join("/", Split(destinationFilePath)), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("The destination is the same file as the source.", nameof(destinationFilePath));

        var path = Split(destinationFilePath);
        await CreateDirectoriesAsync(GetShare(destinationShareName), path.Take(path.Length - 1).ToArray(), cancellationToken).ConfigureAwait(false);

        var failure = $"Failed to copy file '{sourceShareName}/{sourceFilePath}' to '{destinationShareName}/{destinationFilePath}'.";
        var started = await StorageRequestExecutor.ExecuteAsync(
            () => destination.StartCopyAsync(source.Uri, cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);

        // Azure copies in the background. Wait for the result before reporting success.
        var status = started.Value.CopyStatus;
        try {
            while (status == CopyStatus.Pending) {
                await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken).ConfigureAwait(false);
                var properties = await StorageRequestExecutor.ExecuteAsync(
                    () => destination.GetPropertiesAsync(cancellationToken: cancellationToken), failure, cancellationToken).ConfigureAwait(false);
                // Another writer can replace the destination, and then this copy has no status to wait for.
                if (properties.Value.CopyId != started.Value.CopyId)
                    throw new AzureStorageException($"{failure} The destination was changed while copying.");
                status = properties.Value.CopyStatus;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) {
            // Stop Azure copying too. The caller's cancellation matters more than a failure to abort.
            try { await destination.AbortCopyAsync(started.Value.CopyId).ConfigureAwait(false); }
            catch (Azure.RequestFailedException) { }
            throw;
        }
        if (status != CopyStatus.Success)
            throw new AzureStorageException($"{failure} The copy ended as {status}.");
    }
}

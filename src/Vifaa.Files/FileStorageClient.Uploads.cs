namespace Vifaa.Files;

public partial class FileStorageClient {
    /// <summary>
    /// The <see cref="UploadFileAsync(string, string, Stream, bool, string, CancellationToken)"/> operation uploads a file from a stream. Missing directories in the
    /// path are created. The content is written in place, so when a file is replaced and the upload fails, the
    /// old content is already gone.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="content">
    /// The content, read from its current position. The stream must be able to report its length.
    /// </param>
    /// <param name="overwrite">
    /// Replace an existing file. The default is <c>true</c>. When <c>false</c>, the check and the upload are
    /// separate requests, so another writer can create the file in between.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileUploadResult"/> with the ETag of the stored file.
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
    public async Task<FileUploadResult> UploadFileAsync(string shareName, string filePath, Stream content, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        if (content == null) throw new ArgumentNullException(nameof(content));
        if (!content.CanSeek) throw new ArgumentException("The stream must be able to report its length.", nameof(content));

        var share = GetShare(shareName);
        var path = Split(filePath);
        await CreateDirectoriesAsync(share, path.Take(path.Length - 1).ToArray(), cancellationToken).ConfigureAwait(false);

        var failure = $"Failed to upload file '{filePath}' to share '{shareName}'.";
        if (!overwrite && await FileExistsAsync(shareName, filePath, cancellationToken).ConfigureAwait(false))
            throw new AzureStorageException($"{failure} The file already exists.", ShareErrorCode.ResourceAlreadyExists.ToString(), 409);

        var length = content.Length - content.Position;
        var created = await StorageRequestExecutor.ExecuteAsync(
            () => file.CreateAsync(length, new ShareFileCreateOptions(), LeaseConditions.For(leaseId), cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        if (length == 0)
            return new FileUploadResult { ETag = created.Value.ETag.ToString(), LastModified = created.Value.LastModified };

        var uploaded = await StorageRequestExecutor.ExecuteAsync(
            () => file.UploadAsync(content, new ShareFileUploadOptions { Conditions = LeaseConditions.For(leaseId) }, cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        return new FileUploadResult { ETag = uploaded.Value.ETag.ToString(), LastModified = uploaded.Value.LastModified };
    }

    /// <summary>
    /// The <see cref="UploadFileAsync(string, string, byte[], bool, string, CancellationToken)"/> operation uploads a file from a byte array. Missing directories in the
    /// path are created. The content is written in place, so when a file is replaced and the upload fails, the
    /// old content is already gone.
    /// </summary>
    /// <param name="shareName">
    /// The name of the file share: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the share, such as <c>reports/2026/march.pdf</c>.
    /// </param>
    /// <param name="content">
    /// The content of the file.
    /// </param>
    /// <param name="overwrite">
    /// Replace an existing file. The default is <c>true</c>. When <c>false</c>, the check and the upload are
    /// separate requests, so another writer can create the file in between.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="FileUploadResult"/> with the ETag of the stored file.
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
    public async Task<FileUploadResult> UploadFileAsync(string shareName, string filePath, byte[] content, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default) {
        if (content == null) throw new ArgumentNullException(nameof(content));
        using var stream = new MemoryStream(content, writable: false);
        return await UploadFileAsync(shareName, filePath, stream, overwrite, leaseId, cancellationToken).ConfigureAwait(false);
    }
}

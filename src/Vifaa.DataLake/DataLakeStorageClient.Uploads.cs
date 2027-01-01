namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    /// <summary>
    /// The <see cref="UploadFileAsync(string, string, Stream, string, bool, string, CancellationToken)"/> operation
    /// uploads the content of a stream to a file. Missing directories in the path are created. The file holds
    /// nothing until all of the content has arrived, and a failed upload is removed again, so a partial file
    /// never looks complete. When a file is replaced and the upload fails, the old content is already gone. To
    /// replace a file safely, upload under another name and then use <see cref="RenameFileAsync"/>.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="content">
    /// The data to upload, read from its current position. The stream is left open, and does not have to know
    /// its length.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>text/csv</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a file that is already there. The default is <c>true</c>. When <c>false</c>, Azure
    /// refuses the upload if the path is taken, even if another writer took it a moment ago.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeUploadResult"/> with the ETag of the stored file.
    /// </returns>
    /// <remarks>
    /// An <see cref="AzureStorageException"/> will be thrown if a failure occurs. It carries the HTTP status
    /// and the Azure error code.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// A name or path is empty or not one that Azure accepts. The stream cannot be read.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// A required argument is <c>null</c>.
    /// </exception>
    public async Task<DataLakeUploadResult> UploadFileAsync(string fileSystemName, string filePath, Stream content, string? contentType = null, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        if (content == null) throw new ArgumentNullException(nameof(content));
        if (!content.CanRead) throw new ArgumentException("The stream cannot be read.", nameof(content));

        var failure = $"Failed to upload file '{filePath}' to file system '{fileSystemName}'.";
        var headers = string.IsNullOrWhiteSpace(contentType) ? null : new PathHttpHeaders { ContentType = contentType };

        // Read first: a stream that fails at once must not cost the file that is already there.
        var buffer = new byte[GetPartSize(content)];
        var count = await FillAsync(content, buffer, cancellationToken).ConfigureAwait(false);

        var createOptions = new DataLakePathCreateOptions {
            HttpHeaders = headers,
            Conditions = new DataLakeRequestConditions { IfNoneMatch = overwrite ? null : ETag.All, LeaseId = leaseId }
        };
        var created = await StorageRequestExecutor.ExecuteAsync(
            () => file.CreateAsync(createOptions, cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        if (count == 0) return DataLakeUploadResultMapper.ToDataLakeUploadResult(created.Value);

        // The ETag changes when another writer replaces the file. Then neither the flush nor the clean-up may touch it.
        var unchanged = new DataLakeRequestConditions { IfMatch = created.Value.ETag, LeaseId = leaseId };
        try {
            long length = 0;
            while (count > 0) {
                using var part = new MemoryStream(buffer, 0, count, writable: false);
                var offset = length;
                await StorageRequestExecutor.ExecuteAsync(
                    () => file.AppendAsync(part, offset, new DataLakeFileAppendOptions { LeaseId = leaseId }, cancellationToken), failure, cancellationToken).ConfigureAwait(false);
                length += count;
                count = await FillAsync(content, buffer, cancellationToken).ConfigureAwait(false);
            }

            // Nothing is visible until this request. Close tells Azure Storage events that the file is complete.
            var flushOptions = new DataLakeFileFlushOptions { Close = true, HttpHeaders = headers, Conditions = unchanged };
            var flushed = await StorageRequestExecutor.ExecuteAsync(
                () => file.FlushAsync(length, flushOptions, cancellationToken), failure, cancellationToken).ConfigureAwait(false);
            return DataLakeUploadResultMapper.ToDataLakeUploadResult(flushed.Value);
        }
        catch {
            await DeleteUnfinishedAsync(file, unchanged).ConfigureAwait(false);
            throw;
        }
    }

    /// <summary>
    /// The <see cref="UploadFileAsync(string, string, byte[], string, bool, string, CancellationToken)"/> operation
    /// uploads an array of bytes to a file. Missing directories in the path are created. The file holds nothing
    /// until all of the content has arrived, and a failed upload is removed again, so a partial file never
    /// looks complete. When a file is replaced and the upload fails, the old content is already gone. To
    /// replace a file safely, upload under another name and then use <see cref="RenameFileAsync"/>.
    /// </summary>
    /// <param name="fileSystemName">
    /// The name of the file system: 3 to 63 lowercase letters, numbers and single hyphens.
    /// </param>
    /// <param name="filePath">
    /// The path of the file inside the file system, such as <c>raw/2026/march.csv</c>.
    /// </param>
    /// <param name="content">
    /// The bytes to upload.
    /// </param>
    /// <param name="contentType">
    /// Optional. The MIME type, such as <c>text/csv</c>.
    /// </param>
    /// <param name="overwrite">
    /// Whether to replace a file that is already there. The default is <c>true</c>. When <c>false</c>, Azure
    /// refuses the upload if the path is taken, even if another writer took it a moment ago.
    /// </param>
    /// <param name="leaseId">
    /// Optional. The id of the lease on the file. It is required while the file is leased.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional <see cref="CancellationToken"/> to propagate notifications that the operation should be
    /// cancelled.
    /// </param>
    /// <returns>
    /// A <see cref="DataLakeUploadResult"/> with the ETag of the stored file.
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
    public async Task<DataLakeUploadResult> UploadFileAsync(string fileSystemName, string filePath, byte[] content, string? contentType = null, bool overwrite = true, string? leaseId = null, CancellationToken cancellationToken = default) {
        if (content == null) throw new ArgumentNullException(nameof(content));
        using var stream = new MemoryStream(content, writable: false);
        return await UploadFileAsync(fileSystemName, filePath, stream, contentType, overwrite, leaseId, cancellationToken).ConfigureAwait(false);
    }

    // Azure bills writes for every 4 MiB, so larger parts cost the same and need fewer round trips.
    private const int MaxPartSize = 8 * 1024 * 1024;
    private const int MinPartSize = 64 * 1024;

    // A small file does not need a large buffer. The length is only a hint: the stream is read to its end.
    private static int GetPartSize(Stream content) =>
        content.CanSeek ? (int)Math.Clamp(content.Length - content.Position, MinPartSize, MaxPartSize) : MaxPartSize;

    // A stream may return less than was asked for, so read until the part is full or the stream ends.
    private static async Task<int> FillAsync(Stream content, byte[] buffer, CancellationToken cancellationToken) {
        var count = 0;
        while (count < buffer.Length) {
            var read = await content.ReadAsync(buffer, count, buffer.Length - count, cancellationToken).ConfigureAwait(false);
            if (read == 0) break;
            count += read;
        }
        return count;
    }

    // Creating the file left an empty one behind. The caller may have cancelled, so this has its own time limit.
    private static async Task DeleteUnfinishedAsync(DataLakeFileClient file, DataLakeRequestConditions unchanged) {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        try { await file.DeleteIfExistsAsync(unchanged, timeout.Token).ConfigureAwait(false); }
        catch (Exception) {
            // The failure of the upload matters more than a failure to clean up.
        }
    }
}

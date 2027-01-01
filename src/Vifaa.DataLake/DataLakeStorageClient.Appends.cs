namespace Vifaa.DataLake;

public partial class DataLakeStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/datalakestoragegen2/path/update
    private const long MaxAppendBytes = 4000L * 1024 * 1024;

    /// <inheritdoc/>
    public async Task<DataLakeUploadResult> CreateFileAsync(string fileSystemName, string filePath, bool overwrite = false, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        var options = new DataLakePathCreateOptions {
            Conditions = overwrite ? null : new DataLakeRequestConditions { IfNoneMatch = ETag.All }
        };
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => file.CreateAsync(options, cancellationToken),
            $"Failed to create file '{filePath}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return DataLakeUploadResultMapper.ToDataLakeUploadResult(response.Value);
    }

    /// <inheritdoc/>
    public async Task AppendFileAsync(string fileSystemName, string filePath, long offset, Stream content, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset), offset, "The offset cannot be negative.");
        if (content == null) throw new ArgumentNullException(nameof(content));
        if (!content.CanSeek) throw new ArgumentException("The stream must be able to report its length.", nameof(content));
        var length = content.Length - content.Position;
        if (length is 0 or > MaxAppendBytes)
            throw new ArgumentException("An append holds 1 byte to 4000 MiB.", nameof(content));
        await StorageRequestExecutor.ExecuteAsync(
            () => file.AppendAsync(content, offset, new DataLakeFileAppendOptions { LeaseId = leaseId }, cancellationToken),
            $"Failed to append to file '{filePath}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<DataLakeUploadResult> FlushFileAsync(string fileSystemName, string filePath, long position, bool close = true, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        if (position < 0) throw new ArgumentOutOfRangeException(nameof(position), position, "The position cannot be negative.");
        var options = new DataLakeFileFlushOptions { Close = close, Conditions = LeaseConditions.For(leaseId) };
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => file.FlushAsync(position, options, cancellationToken),
            $"Failed to flush file '{filePath}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
        return DataLakeUploadResultMapper.ToDataLakeUploadResult(response.Value);
    }

    /// <inheritdoc/>
    public async Task<Stream> OpenWriteFileAsync(string fileSystemName, string filePath, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        var options = new DataLakeFileOpenWriteOptions { Close = true, OpenConditions = LeaseConditions.For(leaseId) };
        return await StorageRequestExecutor.ExecuteAsync(
            () => file.OpenWriteAsync(overwrite: true, options, cancellationToken),
            $"Failed to open file '{filePath}' in file system '{fileSystemName}' for writing.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task ScheduleFileDeletionAsync(string fileSystemName, string filePath, DateTimeOffset? deleteOn, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        if (deleteOn is { } when && when <= DateTimeOffset.UtcNow)
            throw new ArgumentOutOfRangeException(nameof(deleteOn), when, "Give a time in the future, or null to cancel the deletion.");
        await StorageRequestExecutor.ExecuteAsync(
            () => file.ScheduleDeletionAsync(new DataLakeFileScheduleDeletionOptions(deleteOn), cancellationToken),
            $"Failed to schedule the deletion of file '{filePath}' in file system '{fileSystemName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<Stream> QueryFileAsync(string fileSystemName, string filePath, string query, DataLakeQueryOptions? options = null, CancellationToken cancellationToken = default) {
        var file = GetFile(fileSystemName, filePath, nameof(filePath));
        Guard.NotBlank(query, nameof(query));
        var failure = $"Failed to query file '{filePath}' in file system '{fileSystemName}'.";
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => file.QueryAsync(query, options, cancellationToken), failure, cancellationToken).ConfigureAwait(false);
        return new StorageReadStream(response.Value.Content, failure);
    }
}

using Azure;

namespace Vifaa.Files;

public partial class FileStorageClient {
    // https://learn.microsoft.com/rest/api/storageservices/put-range
    private const long MaxRangeBytes = 4L * 1024 * 1024;

    // https://learn.microsoft.com/azure/storage/files/storage-files-scale-targets
    private const long MaxFileBytes = 4L * 1024 * 1024 * 1024 * 1024;

    /// <inheritdoc/>
    public async Task<FileUploadResult> CreateFileAsync(string shareName, string filePath, long size, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        RequireSize(size, nameof(size));
        await CreateParentDirectoriesAsync(shareName, filePath, cancellationToken).ConfigureAwait(false);
        var response = await StorageRequestExecutor.ExecuteAsync(
            () => file.CreateAsync(size, new ShareFileCreateOptions(), conditions: null, cancellationToken),
            $"Failed to create file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
        return new FileUploadResult { ETag = response.Value.ETag.ToString(), LastModified = response.Value.LastModified };
    }

    /// <inheritdoc/>
    public async Task UploadRangeAsync(string shareName, string filePath, long offset, Stream content, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset), offset, "The offset cannot be negative.");
        if (content == null) throw new ArgumentNullException(nameof(content));
        if (!content.CanSeek) throw new ArgumentException("The stream must be able to report its length.", nameof(content));
        var length = content.Length - content.Position;
        if (length is 0 or > MaxRangeBytes)
            throw new ArgumentException("A range holds 1 byte to 4 MiB.", nameof(content));
        var options = new ShareFileUploadRangeOptions { Conditions = LeaseConditions.For(leaseId) };
        await StorageRequestExecutor.ExecuteAsync(
            () => file.UploadRangeAsync(new HttpRange(offset, length), content, options, cancellationToken),
            $"Failed to write a range of file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task UploadRangeFromUriAsync(string shareName, string filePath, long offset, Uri sourceUri, long sourceOffset, long length, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        if (sourceUri == null) throw new ArgumentNullException(nameof(sourceUri));
        if (!sourceUri.IsAbsoluteUri) throw new ArgumentException("Give the full address of the source.", nameof(sourceUri));
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset), offset, "The offset cannot be negative.");
        if (sourceOffset < 0) throw new ArgumentOutOfRangeException(nameof(sourceOffset), sourceOffset, "The offset cannot be negative.");
        if (length is <= 0 or > MaxRangeBytes) throw new ArgumentOutOfRangeException(nameof(length), length, "A range holds 1 byte to 4 MiB.");
        var options = new ShareFileUploadRangeFromUriOptions { Conditions = LeaseConditions.For(leaseId) };
        await StorageRequestExecutor.ExecuteAsync(
            () => file.UploadRangeFromUriAsync(sourceUri, new HttpRange(offset, length), new HttpRange(sourceOffset, length), options, cancellationToken),
            $"Failed to copy a range into file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task ClearRangeAsync(string shareName, string filePath, long offset, long length, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset), offset, "The offset cannot be negative.");
        if (length <= 0) throw new ArgumentOutOfRangeException(nameof(length), length, "Clear at least one byte.");
        await StorageRequestExecutor.ExecuteAsync(
            () => file.ClearRangeAsync(new HttpRange(offset, length), LeaseConditions.For(leaseId), cancellationToken),
            $"Failed to clear a range of file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<FileRange>> GetFileRangesAsync(string shareName, string filePath, string? previousSnapshot = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        if (previousSnapshot != null) Guard.NotBlank(previousSnapshot, nameof(previousSnapshot));
        var failure = $"Failed to list the ranges of file '{filePath}' in share '{shareName}'.";
        var response = previousSnapshot == null
            ? await StorageRequestExecutor.ExecuteAsync(
                () => file.GetRangeListAsync(new ShareFileGetRangeListOptions(), cancellationToken), failure, cancellationToken).ConfigureAwait(false)
            : await StorageRequestExecutor.ExecuteAsync(
                () => file.GetRangeListDiffAsync(new ShareFileGetRangeListDiffOptions { PreviousSnapshot = previousSnapshot }, cancellationToken),
                failure, cancellationToken).ConfigureAwait(false);
        return response.Value.Ranges.Select(range => ToFileRange(range, isCleared: false))
            .Concat((response.Value.ClearRanges ?? []).Select(range => ToFileRange(range, isCleared: true)))
            .OrderBy(range => range.Offset)
            .ToList();
    }

    /// <inheritdoc/>
    public async Task ResizeFileAsync(string shareName, string filePath, long size, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        RequireSize(size, nameof(size));
        await StorageRequestExecutor.ExecuteAsync(
            () => file.SetHttpHeadersAsync(new ShareFileSetHttpHeadersOptions { NewSize = size }, LeaseConditions.For(leaseId), cancellationToken),
            $"Failed to resize file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<Stream> OpenWriteFileAsync(string shareName, string filePath, long size, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        RequireSize(size, nameof(size));
        await CreateParentDirectoriesAsync(shareName, filePath, cancellationToken).ConfigureAwait(false);
        var options = new ShareFileOpenWriteOptions { MaxSize = size, OpenConditions = LeaseConditions.For(leaseId) };
        return await StorageRequestExecutor.ExecuteAsync(
            () => file.OpenWriteAsync(overwrite: true, position: 0, options, cancellationToken),
            $"Failed to open file '{filePath}' in share '{shareName}' for writing.", cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task SetFileHttpHeadersAsync(string shareName, string filePath, ShareFileHttpHeaders headers, string? leaseId = null, CancellationToken cancellationToken = default) {
        var file = GetFile(shareName, filePath);
        if (headers == null) throw new ArgumentNullException(nameof(headers));
        await StorageRequestExecutor.ExecuteAsync(
            () => file.SetHttpHeadersAsync(new ShareFileSetHttpHeadersOptions { HttpHeaders = headers }, LeaseConditions.For(leaseId), cancellationToken),
            $"Failed to set the headers of file '{filePath}' in share '{shareName}'.", cancellationToken).ConfigureAwait(false);
    }

    private Task CreateParentDirectoriesAsync(string shareName, string filePath, CancellationToken cancellationToken) {
        var path = Split(filePath);
        return CreateDirectoriesAsync(GetShare(shareName), path.Take(path.Length - 1).ToArray(), cancellationToken);
    }

    private static void RequireSize(long size, string paramName) {
        if (size < 0 || size > MaxFileBytes)
            throw new ArgumentOutOfRangeException(paramName, size, "A file holds 0 bytes to 4 TiB.");
    }

    private static FileRange ToFileRange(HttpRange range, bool isCleared) =>
        new() { Offset = range.Offset, Length = range.Length ?? 0, IsCleared = isCleared };
}

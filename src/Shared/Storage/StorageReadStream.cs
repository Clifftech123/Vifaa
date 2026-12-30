#nullable enable
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azure;

namespace Vifaa;

/// <summary>
/// Wraps a stream that reads from Azure while the caller reads it, so that a failure then is reported as
/// <see cref="AzureStorageException"/>, like a failure of the call that opened the stream.
/// </summary>
internal sealed class StorageReadStream : Stream {
    private readonly Stream _content;
    private readonly string _failureMessage;

    internal StorageReadStream(Stream content, string failureMessage) {
        _content = content;
        _failureMessage = failureMessage;
    }

    public override bool CanRead => _content.CanRead;

    public override bool CanSeek => _content.CanSeek;

    public override bool CanWrite => false;

    public override long Length => _content.Length;

    public override long Position {
        get => _content.Position;
        set => _content.Position = value;
    }

    public override int Read(byte[] buffer, int offset, int count) {
        try {
            return _content.Read(buffer, offset, count);
        }
        catch (Exception error) when (error is not (ArgumentException or ObjectDisposedException or NotSupportedException)) {
            throw Failure(error);
        }
    }

    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) {
        try {
            return await _content.ReadAsync(buffer, offset, count, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception error) when (!cancellationToken.IsCancellationRequested &&
            error is not (ArgumentException or ObjectDisposedException or NotSupportedException)) {
            throw Failure(error);
        }
    }

    public override long Seek(long offset, SeekOrigin origin) => _content.Seek(offset, origin);

    public override void Flush() {
    }

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    protected override void Dispose(bool disposing) {
        if (disposing) _content.Dispose();
        base.Dispose(disposing);
    }

    private AzureStorageException Failure(Exception error) => error switch {
        RequestFailedException request => StorageErrors.From(request, _failureMessage),
        _ when SignInFailures.Matches(error) =>
            new AzureStorageException(_failureMessage, SignInFailures.ErrorCode, null, error),
        _ => new AzureStorageException(_failureMessage, error)
    };
}

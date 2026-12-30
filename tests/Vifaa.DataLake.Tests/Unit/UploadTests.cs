using System.Net;
using Vifaa.DataLake.Tests.TestData;

namespace Vifaa.DataLake.Tests.Unit;

/// <summary>An upload is several requests. It must never leave something that looks like a complete file.</summary>
[Trait("Category", "Unit")]
public class UploadTests {
    private const int PartSize = 8 * 1024 * 1024;

    private readonly FakeDataLakeService _azure = new();

    [Fact]
    public async Task UploadCreatesTheFileThenAppendsThenFlushes() {
        var content = _azure.Content();

        var result = await _azure.Client().UploadFileAsync("raw", "2026/march.csv", content, "text/csv");

        Assert.Equal(
            ["PUT /raw/2026/march.csv?resource=file",
             "PATCH /raw/2026/march.csv?action=append&position=0",
             "PATCH /raw/2026/march.csv?action=flush&position=64&close=true"],
            _azure.Requests);
        Assert.Equal(content, _azure.Received[1].Body);
        Assert.Equal("text/csv", _azure.Received[0].Header("x-ms-content-type"));
        Assert.Equal("text/csv", _azure.Received[2].Header("x-ms-content-type"));
        Assert.Equal(("\"0x1\"", new DateTimeOffset(2026, 12, 29, 10, 0, 0, TimeSpan.Zero)), (result.ETag, result.LastModified));
    }

    [Fact]
    public async Task TheFlushOnlyAppliesToTheFileThisUploadCreated() {
        await _azure.Client().UploadFileAsync("raw", "a.bin", _azure.Content());

        Assert.Equal("\"0x1\"", _azure.Received[2].Header("If-Match"));
    }

    [Theory]
    [InlineData(true, null)]
    [InlineData(false, "*")]
    public async Task OverwriteDecidesWhetherAzureMayReplaceTheFile(bool overwrite, string? condition) {
        await _azure.Client().UploadFileAsync("raw", "a.bin", _azure.Content(), overwrite: overwrite);

        Assert.Equal(condition, _azure.Received[0].Header("If-None-Match"));
    }

    [Fact]
    public async Task AFileThatIsAlreadyThereIsLeftAloneWhenOverwriteIsFalse() {
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.Conflict, "PathAlreadyExists");

        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => _azure.Client().UploadFileAsync("raw", "a.bin", _azure.Content(), overwrite: false));

        Assert.Equal((409, "PathAlreadyExists"), (error.StatusCode, error.ErrorCode));
        Assert.Single(_azure.Requests);
    }

    [Fact]
    public async Task ALargeStreamIsSentInPartsFromItsCurrentPosition() {
        var bytes = _azure.Content(2 * PartSize + 100);
        var content = new MemoryStream(bytes) { Position = 50 };

        await _azure.Client().UploadFileAsync("raw", "large.bin", content);

        var parts = _azure.Received.Where(request => request.Uri.Query.Contains("append")).ToList();
        Assert.Equal(["0", $"{PartSize}", $"{2 * PartSize}"], parts.Select(part => part.Uri.Query.Split("position=")[1]));
        Assert.Equal(bytes.Skip(50), parts.SelectMany(part => part.Body));
        Assert.EndsWith($"position={2 * PartSize + 50}&close=true", _azure.Requests.Last());
        Assert.True(content.CanRead);
    }

    [Fact]
    public async Task AStreamThatDoesNotKnowItsLengthAndReturnsLittleAtATimeIsUploadedWhole() {
        var bytes = _azure.Content(1000);

        await _azure.Client().UploadFileAsync("raw", "a.bin", new NetworkLikeStream(bytes));

        Assert.Equal(3, _azure.Received.Count);
        Assert.Equal(bytes, _azure.Received[1].Body);
    }

    [Fact]
    public async Task AnEmptyFileIsOnlyCreated() {
        await _azure.Client().UploadFileAsync("raw", "empty.txt", Array.Empty<byte>());

        Assert.Equal(["PUT /raw/empty.txt?resource=file"], _azure.Requests);
    }

    [Theory]
    [InlineData("action=append")]
    [InlineData("action=flush")]
    public async Task AFailedUploadRemovesTheFileItCreated(string failing) {
        _azure.Respond = request => request.Uri.Query.Contains(failing)
            ? FakeDataLakeService.Response(HttpStatusCode.Forbidden, "AuthorizationFailure")
            : FakeDataLakeService.Ok(request);

        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => _azure.Client().UploadFileAsync("raw", "a.bin", _azure.Content()));

        Assert.Equal((403, "AuthorizationFailure"), (error.StatusCode, error.ErrorCode));
        Assert.Equal(("DELETE", "/raw/a.bin", "\"0x1\""), CleanUp());
    }

    [Fact]
    public async Task ASourceThatFailsPartWayKeepsItsOwnErrorAndLeavesNoFile() {
        var content = new NetworkLikeStream(_azure.Content(PartSize + 10), failAt: PartSize);

        await Assert.ThrowsAsync<IOException>(() => _azure.Client().UploadFileAsync("raw", "a.bin", content));

        Assert.DoesNotContain(_azure.Requests, request => request.Contains("flush"));
        Assert.Equal(("DELETE", "/raw/a.bin", "\"0x1\""), CleanUp());
    }

    [Fact]
    public async Task ASourceThatFailsAtOnceDoesNotTouchTheExistingFile() {
        await Assert.ThrowsAsync<IOException>(
            () => _azure.Client().UploadFileAsync("raw", "a.bin", new NetworkLikeStream(_azure.Content(), failAt: 0)));

        Assert.Empty(_azure.Requests);
    }

    [Fact]
    public async Task CancellingPartWayIsReportedAsCancellationAndLeavesNoFile() {
        using var cancellation = new CancellationTokenSource();
        _azure.Respond = request => {
            if (request.Uri.Query.Contains("append")) cancellation.Cancel();
            return FakeDataLakeService.Ok(request);
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _azure.Client().UploadFileAsync(
            "raw", "a.bin", new MemoryStream(_azure.Content(PartSize + 1)), cancellationToken: cancellation.Token));

        Assert.Equal(("DELETE", "/raw/a.bin", "\"0x1\""), CleanUp());
    }

    [Fact]
    public async Task AFailedCleanUpDoesNotHideTheFailureOfTheUpload() {
        _azure.Respond = request => request.Method == "PUT" ? FakeDataLakeService.Ok(request)
            : request.Method == "DELETE" ? throw new HttpRequestException("offline")
            : FakeDataLakeService.Response(HttpStatusCode.Forbidden, "AuthorizationFailure");

        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => _azure.Client().UploadFileAsync("raw", "a.bin", _azure.Content()));

        Assert.Equal("AuthorizationFailure", error.ErrorCode);
    }

    private (string Method, string Path, string? Condition) CleanUp() {
        var last = _azure.Received.Last();
        return (last.Method, last.Uri.AbsolutePath, last.Header("If-Match"));
    }

    /// <summary>Has no length, returns at most 300 bytes at a time (or 1 MiB for large content) and can break.</summary>
    private sealed class NetworkLikeStream(byte[] bytes, int failAt = int.MaxValue) : MemoryStream(bytes) {
        private readonly int _mostAtATime = bytes.Length > 1024 * 1024 ? 1024 * 1024 : 300;

        public override bool CanSeek => false;

        public override long Length => throw new NotSupportedException();

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) {
            if (Position >= failAt) throw new IOException("The source broke.");
            return Task.FromResult(Read(buffer, offset, Math.Min(count, _mostAtATime)));
        }
    }
}

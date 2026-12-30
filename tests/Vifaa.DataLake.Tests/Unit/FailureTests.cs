using System.Net;
using Vifaa.DataLake.Tests.TestData;

namespace Vifaa.DataLake.Tests.Unit;

/// <summary>Every failure arrives as the Vifaa exception, except a cancellation the caller asked for.</summary>
[Trait("Category", "Unit")]
public class FailureTests {
    private readonly FakeDataLakeService _azure = new();

    [Fact]
    public async Task AFailureCarriesTheStatusAndTheErrorCode() {
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.Forbidden, "AuthorizationPermissionMismatch");

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => _azure.Client().FileExistsAsync("lake", "a.csv"));

        Assert.Equal((403, "AuthorizationPermissionMismatch"), (error.StatusCode, error.ErrorCode));
    }

    [Fact]
    public async Task AFailedSignInThrowsTheStorageException() {
        _azure.Respond = _ => throw new Azure.Identity.AuthenticationFailedException("no identity");
        var lake = _azure.Client();

        var errors = new[] {
            await Assert.ThrowsAsync<AzureStorageException>(() => lake.UploadFileAsync("lake", "a.csv", _azure.Content())),
            await Assert.ThrowsAsync<AzureStorageException>(() => lake.OpenReadFileAsync("lake", "a.csv")),
            await Assert.ThrowsAsync<AzureStorageException>(() => lake.RenameDirectoryAsync("lake", "a", "b")),
            await Assert.ThrowsAsync<AzureStorageException>(async () => { await foreach (var _ in lake.GetPathsAsync("lake")) { } })
        };

        Assert.All(errors, error => Assert.Equal("AuthenticationFailed", error.ErrorCode));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task AnUnreachableServiceThrowsTheStorageException(int retries) {
        _azure.Respond = _ => throw new HttpRequestException("no route");

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => _azure.Client(retries).DeleteFileAsync("lake", "a.csv"));

        Assert.Equal(0, error.StatusCode);
        Assert.Equal(retries + 1, _azure.Received.Count);
    }

    [Fact]
    public async Task CancellingIsReportedAsCancellation() {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var lake = _azure.Client();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => lake.FileExistsAsync("lake", "a.csv", cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => lake.OpenReadFileAsync("lake", "a.csv", cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => lake.RenameDirectoryAsync("lake", "a", "b", cancellation.Token));
    }

    [Fact]
    public async Task AConnectionThatBreaksWhileReadingThrowsTheStorageException() {
        _azure.Respond = _ => {
            var response = FakeDataLakeService.Response(HttpStatusCode.OK);
            response.Content = new StreamContent(new CutOff());
            response.Content.Headers.ContentLength = 100;
            return response;
        };
        var lake = _azure.Client();
        using var content = await lake.OpenReadFileAsync("lake", "a.csv");

        await Assert.ThrowsAsync<AzureStorageException>(() => content!.CopyToAsync(Stream.Null));
        await Assert.ThrowsAsync<AzureStorageException>(() => lake.DownloadFileAsBytesAsync("lake", "a.csv"));
    }

    private sealed class CutOff : MemoryStream {
        public override int Read(byte[] buffer, int offset, int count) => throw new IOException("The connection was cut off.");

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
            throw new IOException("The connection was cut off.");

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            throw new IOException("The connection was cut off.");
    }
}

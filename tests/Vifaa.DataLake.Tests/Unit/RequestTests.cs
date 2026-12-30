using System.Net;
using System.Text;
using Vifaa.DataLake.Models;
using Vifaa.DataLake.Tests.TestData;

namespace Vifaa.DataLake.Tests.Unit;

/// <summary>What the client sends to Azure, and what it makes of the answer.</summary>
[Trait("Category", "Unit")]
public class RequestTests {
    private readonly FakeDataLakeService _azure = new();

    [Fact]
    public async Task AListingFollowsEveryPage() {
        _azure.Respond = request => request.Uri.Query.Contains("continuation=")
            ? Page("""{"paths":[{"name":"raw/2026/b.csv","contentLength":"7","lastModified":"Tue, 29 Dec 2026 10:00:00 GMT","etag":"0x2"}]}""")
            : Page("""{"paths":[{"name":"raw/2026","isDirectory":"true","contentLength":"0","lastModified":"Tue, 29 Dec 2026 10:00:00 GMT","etag":"0x1"}]}""", "next");

        var items = await ToListAsync(_azure.Client().GetPathsAsync("lake", "raw", recursive: true));

        Assert.Equal([("raw/2026", "2026", true, null), ("raw/2026/b.csv", "b.csv", false, 7L)],
            items.Select(item => (item.Path, item.Name, item.IsDirectory, item.Size)));
        Assert.Equal(("0x2", new DateTimeOffset(2026, 12, 29, 10, 0, 0, TimeSpan.Zero)), (items[1].ETag, items[1].LastModified));
        Assert.Equal(2, _azure.Received.Count);
        Assert.All(_azure.Received, request => {
            Assert.Contains("directory=raw", request.Uri.Query);
            Assert.Contains("recursive=true", request.Uri.Query);
        });
        Assert.Contains("continuation=next", _azure.Received[1].Uri.Query);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task WithoutADirectoryTheTopOfTheFileSystemIsListed(string? directory) {
        _azure.Respond = _ => Page("""{"paths":[]}""");

        Assert.Empty(await ToListAsync(_azure.Client().GetPathsAsync("lake", directory)));

        var request = Assert.Single(_azure.Received);
        Assert.DoesNotContain("directory=", request.Uri.Query);
        Assert.Contains("recursive=false", request.Uri.Query);
    }

    [Fact]
    public async Task ListingADirectoryThatDoesNotExistThrowsWhileReading() {
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.NotFound, "PathNotFound");
        var paths = _azure.Client().GetPathsAsync("lake", "typo");

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => ToListAsync(paths));

        Assert.Equal((404, "PathNotFound"), (error.StatusCode, error.ErrorCode));
    }

    [Fact]
    public async Task CancellingAListingIsReportedAsCancellation() {
        using var cancellation = new CancellationTokenSource();
        _azure.Respond = _ => {
            cancellation.Cancel();
            return Page("""{"paths":[]}""", "next");
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => ToListAsync(_azure.Client().GetPathsAsync("lake", cancellationToken: cancellation.Token)));
    }

    [Fact]
    public async Task FileSystemsAreListedByName() {
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.OK, body: Encoding.UTF8.GetBytes("""
            <?xml version="1.0" encoding="utf-8"?><EnumerationResults ServiceEndpoint="https://account.blob.core.windows.net/"><Containers>
            <Container><Name>raw</Name><Properties><Last-Modified>Tue, 29 Dec 2026 10:00:00 GMT</Last-Modified><Etag>"0x1"</Etag></Properties></Container>
            <Container><Name>curated</Name><Properties><Last-Modified>Tue, 29 Dec 2026 10:00:00 GMT</Last-Modified><Etag>"0x1"</Etag></Properties></Container>
            </Containers><NextMarker /></EnumerationResults>
            """), headers: ("Content-Type", "application/xml"));

        Assert.Equal(["raw", "curated"], await ToListAsync(_azure.Client().GetFileSystemsAsync()));
    }

    [Fact]
    public async Task DeletingALargeDirectoryContinuesUntilAzureIsDone() {
        _azure.Respond = request => request.Method == "HEAD" ? FakeDataLakeService.Found(isDirectory: true)
            : request.Uri.Query.Contains("continuation=")
            ? FakeDataLakeService.Ok(request)
            : FakeDataLakeService.Response(HttpStatusCode.OK, headers: ("x-ms-continuation", "more"));

        Assert.True(await _azure.Client().DeleteDirectoryAsync("lake", "old/2020"));

        Assert.Equal(["DELETE /lake/old/2020?recursive=true", "DELETE /lake/old/2020?recursive=true&continuation=more"],
            _azure.Changes.Select(request => $"{request.Method} {request.Uri.PathAndQuery}"));
    }

    [Fact]
    public async Task DeletingAFileNeverAsksForARecursiveDelete() {
        Assert.True(await _azure.Client().DeleteFileAsync("lake", "raw/a.csv"));

        Assert.Equal("/lake/raw/a.csv", Assert.Single(_azure.Changes).Uri.PathAndQuery);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AFileAndADirectoryAreNotDeletedInPlaceOfEachOther(bool isDirectory) {
        _azure.Respond = _ => FakeDataLakeService.Found(isDirectory);

        Assert.False(isDirectory ? await _azure.Client().DeleteFileAsync("lake", "a") : await _azure.Client().DeleteDirectoryAsync("lake", "a"));

        Assert.Empty(_azure.Changes);
    }

    [Fact]
    public async Task DeletingSomethingMissingReturnsFalse() {
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.NotFound, "PathNotFound");

        Assert.False(await _azure.Client().DeleteFileAsync("lake", "a.csv"));
        Assert.False(await _azure.Client().DeleteDirectoryAsync("lake", "a"));
    }

    [Fact]
    public async Task CreatingADirectoryLeavesWhatIsAlreadyThere() {
        Assert.True(await _azure.Client().CreateDirectoryIfNotExistsAsync("lake", "raw/2026"));
        Assert.Equal(["PUT /lake/raw/2026?resource=directory"], _azure.Requests);
        Assert.Equal("*", _azure.Received[0].Header("If-None-Match"));

        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.Conflict, "PathAlreadyExists");
        Assert.False(await _azure.Client().CreateDirectoryIfNotExistsAsync("lake", "raw/2026"));
    }

    [Fact]
    public async Task FileSystemsAreCreatedCheckedAndDeleted() {
        var lake = _azure.Client();
        Assert.True(await lake.CreateFileSystemIfNotExistsAsync("raw"));
        Assert.True(await lake.FileSystemExistsAsync("raw"));
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.Accepted);
        Assert.True(await lake.DeleteFileSystemAsync("raw"));
        Assert.All(_azure.Received, request => Assert.Equal("/raw", request.Uri.AbsolutePath));

        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.NotFound, "ContainerNotFound");
        Assert.False(await lake.FileSystemExistsAsync("raw"));
        Assert.False(await lake.DeleteFileSystemAsync("raw"));
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.Conflict, "ContainerAlreadyExists");
        Assert.False(await lake.CreateFileSystemIfNotExistsAsync("raw"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AFileAndADirectoryAreNotMistakenForEachOther(bool isDirectory) {
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.OK, headers: ("x-ms-meta-hdi_isfolder", isDirectory ? "true" : "false"));
        var lake = _azure.Client();

        Assert.Equal(isDirectory, await lake.DirectoryExistsAsync("lake", "raw"));
        Assert.Equal(!isDirectory, await lake.FileExistsAsync("lake", "raw"));
        Assert.Equal(isDirectory, await lake.OpenReadFileAsync("lake", "raw") == null);
        if (isDirectory)
            Assert.Equal(404, (await Assert.ThrowsAsync<AzureStorageException>(() => lake.GetFileDetailsAsync("lake", "raw"))).StatusCode);
    }

    [Theory]
    [InlineData("BlobNotFound")]
    [InlineData("PathNotFound")]
    public async Task AMissingFileIsFalseOrNull(string code) {
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.NotFound, code);
        var lake = _azure.Client();

        Assert.False(await lake.FileExistsAsync("lake", "a.csv"));
        Assert.False(await lake.DirectoryExistsAsync("lake", "a"));
        Assert.Null(await lake.OpenReadFileAsync("lake", "a.csv"));
        Assert.Null(await lake.DownloadFileAsBytesAsync("lake", "a.csv"));
        var error = await Assert.ThrowsAsync<AzureStorageException>(() => lake.GetFileDetailsAsync("lake", "a.csv"));
        Assert.Equal((404, code), (error.StatusCode, error.ErrorCode));
    }

    [Fact]
    public async Task ReadingFromAFileSystemThatDoesNotExistThrows() {
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.NotFound, "ContainerNotFound");

        await Assert.ThrowsAsync<AzureStorageException>(() => _azure.Client().OpenReadFileAsync("typo", "a.csv"));
        Assert.False(await _azure.Client().FileExistsAsync("typo", "a.csv"));
    }

    [Fact]
    public async Task ADownloadReturnsTheContent() {
        var content = _azure.Content(200_000);
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.OK, body: content);

        Assert.Equal(content, await _azure.Client().DownloadFileAsBytesAsync("lake", "raw/a.bin"));

        Assert.Equal(["GET /lake/raw/a.bin"], _azure.Requests);
    }

    [Fact]
    public async Task DetailsCarryThePropertiesAndMetadata() {
        _azure.Respond = _ => FakeDataLakeService.Response(HttpStatusCode.OK, body: _azure.Content(12), headers:
            [("Content-Type", "text/csv"), ("Content-MD5", "AAECAw=="), ("x-ms-access-tier", "Cool"), ("x-ms-meta-author", "ama")]);

        var details = await _azure.Client().GetFileDetailsAsync("lake", "raw/a.csv");

        Assert.Equal(("lake", "raw/a.csv", 12L, "text/csv", "AAECAw==", "Cool", "ama", "\"0x1\""),
            (details.FileSystemName, details.Path, details.Size, details.ContentType, details.ContentHash, details.AccessTier, details.Metadata["AUTHOR"], details.ETag));
        Assert.Equal((28, 29), (details.CreatedOn.Day, details.LastModified.Day));
    }

    [Theory]
    [InlineData("a b/ä+#%2F?&=.csv", "a%20b/%C3%A4%2B%23%252F%3F%26%3D.csv")]
    [InlineData("dt=2026-12-29/part 0.parquet", "dt%3D2026-12-29/part%200.parquet")]
    public async Task SpecialCharactersStayPartOfThePath(string path, string encoded) {
        await _azure.Client().UploadFileAsync("lake", path, _azure.Content());
        await _azure.Client().DeleteFileAsync("lake", path);
        await _azure.Client().OpenReadFileAsync("lake", path);
        await _azure.Client().RenameFileAsync("lake", path, "plain.csv");

        Assert.All(_azure.Received.SkipLast(1), request => Assert.Equal($"/lake/{encoded}", request.Uri.AbsolutePath));
        Assert.Equal($"/lake/{encoded}", _azure.Received[^1].Header("x-ms-rename-source"));
    }

    [Fact]
    public async Task SpecialCharactersInANewPathAreKept() {
        await _azure.Client().RenameFileAsync("lake", "a.csv", "a b/100%25 #1.csv");

        Assert.Equal("/lake/a%20b/100%2525%20%231.csv", Assert.Single(_azure.Changes).Uri.AbsolutePath);
    }

    private static HttpResponseMessage Page(string json, string? continuation = null) {
        var headers = continuation == null ? [("Content-Type", "application/json")]
            : new[] { ("Content-Type", "application/json"), ("x-ms-continuation", continuation) };
        return FakeDataLakeService.Response(HttpStatusCode.OK, body: Encoding.UTF8.GetBytes(json), headers: headers);
    }

    private static async Task<List<T>> ToListAsync<T>(IAsyncEnumerable<T> source) {
        var items = new List<T>();
        await foreach (var item in source) items.Add(item);
        return items;
    }
}

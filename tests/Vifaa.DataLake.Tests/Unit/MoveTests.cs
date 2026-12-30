using System.Net;
using Vifaa.DataLake.Tests.TestData;

namespace Vifaa.DataLake.Tests.Unit;

/// <summary>A move is one request to Azure, and does not replace anything unless asked.</summary>
[Trait("Category", "Unit")]
public class MoveTests {
    private readonly FakeDataLakeService _azure = new();

    private void Holds(bool isDirectory, Func<FakeRequest, HttpResponseMessage>? change = null) =>
        _azure.Respond = request => request.Method == "HEAD" ? FakeDataLakeService.Found(isDirectory) : (change ?? FakeDataLakeService.Ok)(request);

    [Fact]
    public async Task RenamingADirectoryIsOneRequestThatRefusesToReplace() {
        Holds(isDirectory: true);
        await _azure.Client().RenameDirectoryAsync("lake", "staging/run 1", "published/march");

        var request = Assert.Single(_azure.Changes);
        Assert.Equal(("PUT", "https://account.dfs.core.windows.net/lake/published/march"),
            (request.Method, request.Uri.GetLeftPart(UriPartial.Path)));
        Assert.Equal("/lake/staging/run%201", request.Header("x-ms-rename-source"));
        Assert.Equal("*", request.Header("If-None-Match"));
    }

    [Theory]
    [InlineData(false, "*")]
    [InlineData(true, null)]
    public async Task OverwriteDecidesWhetherAFileMayBeReplaced(bool overwrite, string? condition) {
        await _azure.Client().RenameFileAsync("lake", "a.tmp", "a.csv", overwrite);

        Assert.Equal(condition, Assert.Single(_azure.Changes).Header("If-None-Match"));
    }

    [Fact]
    public async Task MovingNamesBothFileSystems() {
        await _azure.Client().MoveFileAsync("inbox", "a.csv", "archive", "2026/a.csv");
        Holds(isDirectory: true);
        await _azure.Client().MoveDirectoryAsync("inbox", "march", "archive", "march");

        Assert.Equal(["/archive/2026/a.csv", "/archive/march"], _azure.Changes.Select(request => request.Uri.AbsolutePath));
        Assert.Equal(["/inbox/a.csv", "/inbox/march"], _azure.Changes.Select(request => request.Header("x-ms-rename-source")));
    }

    [Fact]
    public async Task MissingDirectoriesInTheNewPathAreCreated() {
        Holds(isDirectory: false, request => _azure.Changes.Count() == 1
            ? FakeDataLakeService.Response(HttpStatusCode.NotFound, "RenameDestinationParentPathNotFound")
            : FakeDataLakeService.Ok(request));

        await _azure.Client().RenameFileAsync("lake", "a.csv", "x/y/a.csv");

        Assert.Equal(["/lake/x/y/a.csv", "/lake/x/y", "/lake/x/y/a.csv"], _azure.Changes.Select(request => request.Uri.AbsolutePath));
        Assert.Contains("resource=directory", _azure.Changes.ElementAt(1).Uri.Query);
        Assert.Equal("*", _azure.Changes.ElementAt(2).Header("If-None-Match"));
    }

    [Theory]
    [InlineData(HttpStatusCode.Conflict, "PathAlreadyExists")]
    [InlineData(HttpStatusCode.NotFound, "SourcePathNotFound")]
    public async Task AFailedMoveCarriesTheAzureError(HttpStatusCode status, string code) {
        Holds(isDirectory: true, _ => FakeDataLakeService.Response(status, code));

        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => _azure.Client().RenameDirectoryAsync("lake", "a", "b"));

        Assert.Equal(((int)status, code), (error.StatusCode, error.ErrorCode));
    }

    [Fact]
    public async Task ADirectoryThatWasOnlyPartlyMovedIsNotReportedAsMoved() {
        Holds(isDirectory: true, _ => FakeDataLakeService.Response(HttpStatusCode.Created, headers: ("x-ms-continuation", "more")));

        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => _azure.Client().RenameDirectoryAsync("lake", "a", "b"));

        Assert.Contains("hierarchical namespace", error.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AFileAndADirectoryAreNotMovedInPlaceOfEachOther(bool isDirectory) {
        Holds(isDirectory);
        var lake = _azure.Client();

        foreach (var move in isDirectory
            ? new[] { () => lake.RenameFileAsync("lake", "a", "b", overwrite: true), () => lake.MoveFileAsync("lake", "a", "other", "a") }
            : [() => lake.RenameDirectoryAsync("lake", "a", "b"), () => lake.MoveDirectoryAsync("lake", "a", "other", "a")]) {
            var error = await Assert.ThrowsAsync<AzureStorageException>(move);
            Assert.Equal((404, "PathNotFound"), (error.StatusCode, error.ErrorCode));
        }

        Assert.Empty(_azure.Changes);
    }

    [Theory]
    [InlineData("a.csv")]
    [InlineData("what?.csv")]
    [InlineData("a/../b.csv")]
    public async Task ANewPathThatIsTheSameOrWouldMeanSomethingElseIsRejected(string newPath) {
        var error = await Assert.ThrowsAsync<ArgumentException>(() => _azure.Client().RenameFileAsync("lake", "a.csv", newPath));

        Assert.Equal("newFilePath", error.ParamName);
        Assert.Empty(_azure.Requests);
    }

    [Fact]
    public async Task ASasTokenAlsoAllowsReadingTheSource() {
        var client = DataLakeStorageClient.FromClient(new Azure.Storage.Files.DataLake.DataLakeServiceClient(
            new Uri("https://account.dfs.core.windows.net"), new Azure.AzureSasCredential("sv=2024-11-04&sig=abc"), _azure.Options()));

        await client.RenameFileAsync("lake", "a.csv", "b.csv");

        Assert.Equal("/lake/a.csv?sv=2024-11-04&sig=abc", Assert.Single(_azure.Changes).Header("x-ms-rename-source"));
    }
}

using System.Net;
using Azure.Core.Pipeline;
using Azure.Storage;
using Azure.Storage.Files.DataLake;
using Azure.Storage.Files.DataLake.Models;
using Vifaa.DataLake.Models;
using Vifaa.Tests;

namespace Vifaa.DataLake.Tests.Unit;

/// <summary>
/// The requests Azure receives for access control, writes in parts, leases, soft delete and signatures, and what the
/// client makes of the answers. Azurite has no hierarchical namespace, so these run against a recorded transport.
/// </summary>
[Trait("Category", "Unit")]
public class OperationTests {
    private const string Account = "https://contoso.dfs.core.windows.net";
    private const string LeaseId = "6e4b7c4a-2a8f-4a3e-9d43-5b1f0b7d2c11";

    private static (DataLakeStorageClient Lake, FakeHttpHandler Http) Create(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) {
        var http = new FakeHttpHandler(respond ?? Ok);
        var options = new DataLakeClientOptions { Transport = new HttpClientTransport(new HttpClient(http)), Retry = { MaxRetries = 0 } };
        var sdk = new DataLakeServiceClient(new Uri(Account), new StorageSharedKeyCredential("contoso", Convert.ToBase64String(new byte[32])), options);
        return (DataLakeStorageClient.FromClient(sdk), http);
    }

    // Enough of a success answer for every write the SDK parses, with the status Azure documents for each.
    private static HttpResponseMessage Ok(HttpRequestMessage request) => FakeHttpHandler.Answer(Status(request), null,
        ("ETag", "\"0x1\""), ("Last-Modified", "Thu, 01 Jan 2026 10:00:00 GMT"), ("x-ms-lease-id", LeaseId));

    private static HttpStatusCode Status(HttpRequestMessage request) {
        var query = request.RequestUri!.Query;
        if (request.Headers.TryGetValues("x-ms-lease-action", out var action) && action.Single() == "acquire") return HttpStatusCode.Created;
        if (query.Contains("action=append")) return HttpStatusCode.Accepted;
        if (request.Method == HttpMethod.Put && !query.Contains("comp=")) return HttpStatusCode.Created;
        return HttpStatusCode.OK;
    }

    [Fact]
    public async Task AccessControlIsReadWithSignInNames() {
        var (lake, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, null,
            ("ETag", "\"0x1\""), ("Last-Modified", "Thu, 01 Jan 2026 10:00:00 GMT"),
            ("x-ms-owner", "ada@contoso.com"), ("x-ms-group", "g1"), ("x-ms-permissions", "rwxr-x---"),
            ("x-ms-acl", "user::rwx,group::r-x,other::---")));

        var access = await lake.GetAccessControlAsync("lake", "raw/a.csv", userPrincipalName: true);

        Assert.Equal(("ada@contoso.com", "g1", "rwxr-x---"), (access.Owner, access.Group, access.Permissions.ToSymbolicPermissions()));
        Assert.Equal(3, access.AccessControlList.Count());
        Assert.Equal(("getAccessControl", "true"), (http.Last.Query("action"), http.Last.Query("upn")));
    }

    [Theory]
    [InlineData("rwxr-x---", "rwxr-x---")]
    [InlineData("0750", "rwxr-x---")]
    public async Task PermissionsAreSymbolicOrOctal(string given, string sent) {
        var (lake, http) = Create();

        await lake.SetPermissionsAsync("lake", "raw", given);

        Assert.Equal(("setAccessControl", sent), (http.Last.Query("action"), http.Last.Header("x-ms-permissions")));
    }

    [Fact]
    public async Task BadPermissionsOrNoOwnerAreRejectedBeforeAnyRequest() {
        var (lake, http) = Create();

        await Assert.ThrowsAsync<ArgumentException>(() => lake.SetPermissionsAsync("lake", "raw", "everything"));
        await Assert.ThrowsAsync<ArgumentException>(() => lake.SetOwnerAsync("lake", "raw", owner: null, group: " "));
        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task ARecursiveChangeReportsItsCountsAndFailures() {
        const string json = """{"directoriesSuccessful":2,"filesSuccessful":3,"failureCount":1,"failedEntries":[{"errorMessage":"denied","name":"raw/b.csv","type":"FILE"}]}""";
        var (lake, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, json, ("Content-Type", "application/json")));

        var result = await lake.UpdateAccessControlRecursiveAsync("lake", "raw",
            PathAccessControlExtensions.ParseAccessControlList("group:g2:r-x"), continueOnFailure: true);

        Assert.Equal((2L, 3L, 1L), (result.DirectoriesChanged, result.FilesChanged, result.FailureCount));
        Assert.Equal([("raw/b.csv", false, "denied")], result.Failures);
        Assert.Null(result.ContinuationToken);
        Assert.Equal(("setAccessControlRecursive", "modify", "true"), (http.Last.Query("action"), http.Last.Query("mode"), http.Last.Query("forceFlag")));
    }

    [Fact]
    public async Task AppendsAreCommittedByAFlush() {
        var (lake, http) = Create();

        await lake.AppendFileAsync("lake", "raw/a.csv", 10, new MemoryStream([1, 2, 3, 4]), LeaseId);
        Assert.Equal(("append", "10", LeaseId), (http.Last.Query("action"), http.Last.Query("position"), http.Last.Header("x-ms-lease-id")));

        await lake.FlushFileAsync("lake", "raw/a.csv", 14);
        Assert.Equal(("flush", "14", "true"), (http.Last.Query("action"), http.Last.Query("position"), http.Last.Query("close")));
    }

    [Fact]
    public async Task ADeletionIsScheduledOrCancelled() {
        var (lake, http) = Create();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => lake.ScheduleFileDeletionAsync("lake", "a.csv", DateTimeOffset.UtcNow.AddDays(-1)));
        Assert.Empty(http.Requests);

        await lake.ScheduleFileDeletionAsync("lake", "a.csv", deleteOn: null);
        Assert.Equal(("expiry", "NeverExpire"), (http.Last.Query("comp"), http.Last.Header("x-ms-expiry-option")));
    }

    [Fact]
    public async Task APathLeaseLastsFifteenToSixtySecondsOrUntilReleased() {
        var (lake, http) = Create();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => lake.AcquirePathLeaseAsync("lake", "a.csv", TimeSpan.FromSeconds(90)));
        var lease = await lake.AcquirePathLeaseAsync("lake", "a.csv");

        Assert.Equal(LeaseId, lease);
        Assert.Equal(("acquire", "-1"), (http.Last.Header("x-ms-lease-action"), http.Last.Header("x-ms-lease-duration")));
    }

    [Fact]
    public async Task ADeletedPathIsRestoredByItsDeletionId() {
        var (lake, http) = Create();

        await lake.UndeletePathAsync("lake", "raw/a.csv", "132549163");

        Assert.Equal("undelete", http.Last.Query("comp"));
        Assert.Contains("deletionid=132549163", http.Last.Header("x-ms-undelete-source"));
    }

    [Fact]
    public async Task ADirectoryThatIsAFileIsNotFound() {
        var (lake, _) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, null,
            ("ETag", "\"0x1\""), ("Last-Modified", "Thu, 01 Jan 2026 10:00:00 GMT"), ("x-ms-resource-type", "file")));

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => lake.GetDirectoryDetailsAsync("lake", "raw/a.csv"));

        Assert.Equal(404, error.StatusCode);
    }

    [Fact]
    public async Task LimitsAreCheckedBeforeAnyRequest() {
        var (lake, http) = Create();
        var tags = Enumerable.Range(0, 11).ToDictionary(i => $"k{i}", i => "v");
        var policies = Enumerable.Range(0, 6).Select(i => new DataLakeSignedIdentifier { Id = $"p{i}" });

        await Assert.ThrowsAsync<ArgumentException>(() => lake.SetPathTagsAsync("lake", "a.csv", tags));
        await Assert.ThrowsAsync<ArgumentException>(() => lake.SetFileSystemAccessPolicyAsync("lake", policies));
        await Assert.ThrowsAsync<ArgumentException>(() => lake.AppendFileAsync("lake", "a.csv", 0, new MemoryStream()));
        Assert.Empty(http.Requests);
    }

    [Fact]
    public void ADirectoryLinkCoversItsDepth() {
        var (lake, _) = Create();

        var uri = lake.GenerateDirectorySasUri("lake", "raw/2026", TimeSpan.FromMinutes(10));
        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);

        Assert.Equal(("d", "2", "rl", "https"), (query["sr"], query["sdd"], query["sp"], query["spr"]));
    }

    [Fact]
    public void AFileLinkNamesOneFile() {
        var (lake, _) = Create();

        var query = System.Web.HttpUtility.ParseQueryString(
            lake.GenerateFileSasUri("lake", "raw/a.csv", TimeSpan.FromMinutes(10), DataLakeAccessPermissions.Read | DataLakeAccessPermissions.Write).Query);

        Assert.Equal(("b", "rw"), (query["sr"], query["sp"]));
        Assert.Throws<ArgumentException>(() => lake.GenerateFileSasUri("lake", "raw/a.csv", TimeSpan.FromMinutes(10), DataLakeAccessPermissions.None));
    }
}

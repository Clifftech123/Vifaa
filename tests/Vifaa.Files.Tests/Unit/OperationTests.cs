using System.Net;
using Azure.Core.Pipeline;
using Azure.Storage;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Vifaa.Files.Models;
using Vifaa.Tests;

namespace Vifaa.Files.Tests.Unit;

/// <summary>
/// The requests Azure receives for ranges, snapshots, leases, handles and links, and what the client makes of the
/// answers. Azurite has no Files emulator, so these run against a recorded transport.
/// </summary>
[Trait("Category", "Unit")]
public class OperationTests {
    private const string Account = "https://contoso.file.core.windows.net";
    private const string LeaseId = "6e4b7c4a-2a8f-4a3e-9d43-5b1f0b7d2c11";

    private static (FileStorageClient Files, FakeHttpHandler Http) Create(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) {
        var http = new FakeHttpHandler(respond ?? Ok);
        var options = new ShareClientOptions { Transport = new HttpClientTransport(new HttpClient(http)), Retry = { MaxRetries = 0 } };
        var sdk = new ShareServiceClient(new Uri(Account), new StorageSharedKeyCredential("contoso", Convert.ToBase64String(new byte[32])), options);
        return (FileStorageClient.FromClient(sdk), http);
    }

    // Enough of a success answer for every write the SDK parses, with the status Azure documents for each.
    private static HttpResponseMessage Ok(HttpRequestMessage request) => FakeHttpHandler.Answer(Status(request), null,
        ("ETag", "\"0x1\""), ("Last-Modified", "Thu, 01 Jan 2026 10:00:00 GMT"), ("x-ms-lease-id", LeaseId),
        ("x-ms-copy-id", "copy-1"), ("x-ms-copy-status", "pending"), ("x-ms-snapshot", "2026-01-01T10:00:00.0000000Z"));

    private static HttpStatusCode Status(HttpRequestMessage request) {
        var query = request.RequestUri!.Query;
        if (request.Headers.Contains("x-ms-copy-source")) return HttpStatusCode.Accepted;
        if (request.Method != HttpMethod.Put || query.Contains("comp=properties") || query.Contains("comp=rename")) return HttpStatusCode.OK;
        return HttpStatusCode.Created;
    }

    [Fact]
    public async Task ARangeIsWrittenInPlaceUnderTheLease() {
        var (files, http) = Create();

        await files.UploadRangeAsync("docs", "a/b.bin", 10, new MemoryStream([1, 2, 3, 4]), LeaseId);

        Assert.Equal("range", http.Last.Query("comp"));
        Assert.Equal(("bytes=10-13", "update", LeaseId), (http.Last.Header("x-ms-range"), http.Last.Header("x-ms-write"), http.Last.Header("x-ms-lease-id")));
    }

    [Fact]
    public async Task ARangeHoldsOneByteToFourMebibytes() {
        var (files, http) = Create();

        await Assert.ThrowsAsync<ArgumentException>(() => files.UploadRangeAsync("docs", "b.bin", 0, new MemoryStream()));
        await Assert.ThrowsAsync<ArgumentException>(() => files.UploadRangeAsync("docs", "b.bin", 0, new MemoryStream(new byte[4 * 1024 * 1024 + 1])));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => files.UploadRangeAsync("docs", "b.bin", -1, new MemoryStream([1])));
        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task ClearingARangeFreesIt() {
        var (files, http) = Create();

        await files.ClearRangeAsync("docs", "b.bin", 512, 512);

        Assert.Equal(("bytes=512-1023", "clear"), (http.Last.Header("x-ms-range"), http.Last.Header("x-ms-write")));
    }

    [Fact]
    public async Task RangesComeBackInOrderWithTheClearedOnesMarked() {
        const string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Ranges>" +
            "<Range><Start>1024</Start><End>2047</End></Range><ClearRange><Start>0</Start><End>511</End></ClearRange></Ranges>";
        var (files, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, xml,
            ("ETag", "\"0x1\""), ("Last-Modified", "Thu, 01 Jan 2026 10:00:00 GMT"), ("x-ms-content-length", "4096")));

        var ranges = await files.GetFileRangesAsync("docs", "b.bin", "2026-01-01T09:00:00.0000000Z");

        Assert.Equal([(0L, 512L, true), (1024L, 1024L, false)], ranges.Select(r => (r.Offset, r.Length, r.IsCleared)));
        Assert.Equal("2026-01-01T09:00:00.0000000Z", http.Last.Query("prevsharesnapshot"));
    }

    [Fact]
    public async Task ResizingSetsTheNewLength() {
        var (files, http) = Create();

        await files.ResizeFileAsync("docs", "b.bin", 2048);

        Assert.Equal(("properties", "2048"), (http.Last.Query("comp"), http.Last.Header("x-ms-content-length")));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => files.ResizeFileAsync("docs", "b.bin", -1));
    }

    [Fact]
    public async Task RenamingMovesTheFileInsideTheShare() {
        var (files, http) = Create();

        await files.RenameFileAsync("docs", "a/old.txt", "b/new.txt", overwrite: true);

        Assert.Equal("/docs/b/new.txt", http.Last.Uri.AbsolutePath);
        Assert.Equal("rename", http.Last.Query("comp"));
        Assert.EndsWith("/docs/a/old.txt", Uri.UnescapeDataString(http.Last.Header("x-ms-file-rename-source")!));
        Assert.Equal("true", http.Last.Header("x-ms-file-rename-replace-if-exists"));
    }

    [Fact]
    public async Task AFileLeaseLastsUntilItIsReleased() {
        var (files, http) = Create();

        var lease = await files.AcquireFileLeaseAsync("docs", "b.bin");

        Assert.Equal(LeaseId, lease);
        Assert.Equal(("acquire", "-1"), (http.Last.Header("x-ms-lease-action"), http.Last.Header("x-ms-lease-duration")));
    }

    [Fact]
    public async Task AShareLeaseLastsFifteenToSixtySeconds() {
        var (files, http) = Create();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => files.AcquireShareLeaseAsync("docs", TimeSpan.FromSeconds(5)));
        await files.AcquireShareLeaseAsync("docs", TimeSpan.FromSeconds(30));

        Assert.Equal(("lease", "30"), (http.Last.Query("comp"), http.Last.Header("x-ms-lease-duration")));
    }

    [Fact]
    public async Task DeletingUnderALeaseSendsTheLease() {
        var (files, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.Accepted));

        Assert.True(await files.DeleteFileAsync("docs", "b.bin", LeaseId));

        Assert.Equal(LeaseId, http.Last.Header("x-ms-lease-id"));
    }

    [Fact]
    public async Task SnapshotsOfOtherSharesWithTheSamePrefixAreLeftOut() {
        const string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><EnumerationResults ServiceEndpoint=\"https://contoso.file.core.windows.net/\"><Shares>" +
            "<Share><Name>docs</Name><Properties><Last-Modified>Thu, 01 Jan 2026 10:00:00 GMT</Last-Modified><Etag>\"1\"</Etag><Quota>5</Quota></Properties></Share>" +
            "<Share><Name>docs</Name><Snapshot>2026-01-01T10:00:00.0000000Z</Snapshot><Properties><Last-Modified>Thu, 01 Jan 2026 10:00:00 GMT</Last-Modified><Etag>\"1\"</Etag><Quota>5</Quota></Properties></Share>" +
            "<Share><Name>docs-old</Name><Snapshot>2026-01-01T11:00:00.0000000Z</Snapshot><Properties><Last-Modified>Thu, 01 Jan 2026 10:00:00 GMT</Last-Modified><Etag>\"1\"</Etag><Quota>5</Quota></Properties></Share>" +
            "</Shares><NextMarker /></EnumerationResults>";
        var (files, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, xml));

        var snapshots = new List<string>();
        await foreach (var snapshot in files.GetShareSnapshotsAsync("docs")) snapshots.Add(snapshot);

        Assert.Equal(["2026-01-01T10:00:00.0000000Z"], snapshots);
        Assert.Equal("docs", http.Last.Query("prefix"));
        Assert.Equal("snapshots", http.Last.Query("include"), ignoreCase: true);
    }

    [Fact]
    public async Task DeletedSharesCarryTheirVersion() {
        const string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><EnumerationResults ServiceEndpoint=\"https://contoso.file.core.windows.net/\"><Shares>" +
            "<Share><Name>docs</Name><Deleted>true</Deleted><Version>01DA</Version><Properties><Last-Modified>Thu, 01 Jan 2026 10:00:00 GMT</Last-Modified><Etag>\"1\"</Etag><Quota>5</Quota>" +
            "<DeletedTime>Thu, 01 Jan 2026 10:00:00 GMT</DeletedTime><RemainingRetentionDays>6</RemainingRetentionDays></Properties></Share>" +
            "</Shares><NextMarker /></EnumerationResults>";
        var (files, _) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK, xml));

        var deleted = new List<FileDeletedShare>();
        await foreach (var share in files.GetDeletedSharesAsync()) deleted.Add(share);

        Assert.Equal([("docs", "01DA", 6)], deleted.Select(s => (s.Name, s.VersionId, s.RemainingRetentionDays ?? 0)));
    }

    [Fact]
    public async Task DeletingAShareCanTakeItsSnapshotsWithIt() {
        var (files, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.Accepted));

        await files.DeleteShareAsync("docs", includeSnapshots: true);
        Assert.Equal("include", http.Last.Header("x-ms-delete-snapshots"));

        await files.DeleteShareSnapshotAsync("docs", "2026-01-01T10:00:00.0000000Z");
        Assert.Equal("2026-01-01T10:00:00.0000000Z", http.Last.Query("sharesnapshot"));
    }

    [Fact]
    public async Task OpenHandlesAreListedAndCounted() {
        const string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><EnumerationResults><Entries><Handle>" +
            "<HandleId>77</HandleId><Path>a/b.txt</Path><FileId>1</FileId><ParentId>0</ParentId><SessionId>9</SessionId>" +
            "<ClientIp>10.0.0.1:445</ClientIp><ClientName>laptop</ClientName><OpenTime>Thu, 01 Jan 2026 10:00:00 GMT</OpenTime>" +
            "</Handle></Entries><NextMarker /></EnumerationResults>";
        var (files, http) = Create(request => request.RequestUri!.Query.Contains("forceclosehandles")
            ? FakeHttpHandler.Answer(HttpStatusCode.OK, null, ("x-ms-number-of-handles-closed", "3"), ("x-ms-number-of-handles-failed", "1"))
            : FakeHttpHandler.Answer(HttpStatusCode.OK, xml));

        var handles = new List<FileHandle>();
        await foreach (var handle in files.GetDirectoryHandlesAsync("docs", recursive: true)) handles.Add(handle);
        Assert.Equal([("77", "a/b.txt", "laptop")], handles.Select(h => (h.HandleId, h.Path, h.ClientName)));
        Assert.Equal("true", http.Last.Header("x-ms-recursive"));

        var closed = await files.CloseDirectoryHandlesAsync("docs", "a");
        Assert.Equal((3, 1, "*"), (closed.ClosedCount, closed.FailedCount, http.Last.Header("x-ms-handle-id")));
    }

    [Fact]
    public async Task ClosingOneHandleNeedsItsId() {
        var (files, http) = Create();

        await Assert.ThrowsAsync<ArgumentException>(() => files.CloseHandleAsync("docs", "*"));

        Assert.Empty(http.Requests);
    }

    [Fact]
    public async Task ACopyFromAnAddressReturnsItsId() {
        var (files, http) = Create();

        var copyId = await files.StartCopyFileFromUriAsync("docs", "b.bin", new Uri("https://other.blob.core.windows.net/c/b.bin?sig=x"));

        Assert.Equal("copy-1", copyId);
        Assert.Equal("https://other.blob.core.windows.net/c/b.bin?sig=x", http.Last.Header("x-ms-copy-source"));
    }

    [Fact]
    public async Task TheAccessTierOfAShareIsChanged() {
        var (files, http) = Create();

        await files.SetShareAccessTierAsync("docs", ShareAccessTier.Cool);

        Assert.Equal("Cool", http.Last.Header("x-ms-access-tier"));
    }

    [Fact]
    public async Task AShareHasAtMostFiveAccessPolicies() {
        var (files, http) = Create();
        var policies = Enumerable.Range(0, 6).Select(i => new ShareSignedIdentifier { Id = $"p{i}" });

        await Assert.ThrowsAsync<ArgumentException>(() => files.SetShareAccessPolicyAsync("docs", policies));

        Assert.Empty(http.Requests);
    }

    [Fact]
    public void AFileLinkNamesTheFileAndItsPermissions() {
        var (files, _) = Create();

        var uri = files.GenerateFileSasUri("docs", "a/b.pdf", TimeSpan.FromMinutes(10), FileAccessPermissions.Read | FileAccessPermissions.Write);
        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);

        Assert.Equal("/docs/a/b.pdf", uri.AbsolutePath);
        Assert.Equal(("f", "rw", "https"), (query["sr"], query["sp"], query["spr"]));
        Assert.Throws<ArgumentException>(() => files.GenerateFileSasUri("docs", "a/b.pdf", TimeSpan.FromMinutes(10), FileAccessPermissions.List));
    }

    [Fact]
    public void AShareLinkCanList() {
        var (files, _) = Create();

        var query = System.Web.HttpUtility.ParseQueryString(files.GenerateShareSasUri("docs", TimeSpan.FromMinutes(10), FileAccessPermissions.Read | FileAccessPermissions.List).Query);

        Assert.Equal(("s", "rl"), (query["sr"], query["sp"]));
    }
}

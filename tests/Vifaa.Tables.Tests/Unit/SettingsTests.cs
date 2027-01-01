using System.Net;
using Azure.Core.Pipeline;
using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using Vifaa.Tables.Models;
using Vifaa.Tests;

namespace Vifaa.Tables.Tests.Unit;

/// <summary>Access policies, signatures and column selection, against a recorded transport.</summary>
[Trait("Category", "Unit")]
public class SettingsTests {
    public sealed class Customer : TableStorageEntity {
        public string? Name { get; set; }
    }

    private static (TableStorageClient Tables, FakeHttpHandler Http) Create(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) {
        var http = new FakeHttpHandler(respond ?? (_ => FakeHttpHandler.Answer(HttpStatusCode.NoContent)));
        var options = new TableClientOptions { Transport = new HttpClientTransport(new HttpClient(http)), Retry = { MaxRetries = 0 } };
        var sdk = new TableServiceClient(new Uri("https://contoso.table.core.windows.net"), new TableSharedKeyCredential("contoso", Convert.ToBase64String(new byte[32])), options);
        return (TableStorageClient.FromClient(sdk), http);
    }

    [Fact]
    public void ATableLinkCanBeLimitedToOnePartition() {
        var (tables, _) = Create();

        var uri = tables.GenerateTableSasUri("customers", TimeSpan.FromMinutes(10), TableAccessPermissions.Read | TableAccessPermissions.Update, "tenant-7");
        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);

        Assert.Equal(("ru", "tenant-7", "tenant-7", "customers"), (query["sp"], query["spk"], query["epk"], query["tn"]));
    }

    [Fact]
    public void ALinkNeedsTheAccountKey() {
        var sdk = new TableServiceClient(new Uri("https://contoso.table.core.windows.net?sv=2024&sig=x"));

        Assert.Throws<InvalidOperationException>(() => TableStorageClient.FromClient(sdk).GenerateTableSasUri("customers", TimeSpan.FromMinutes(10)));
    }

    [Fact]
    public async Task AQueryCanReadOnlySomeProperties() {
        var (tables, http) = Create(_ => FakeHttpHandler.Answer(HttpStatusCode.OK,
            """{"value":[{"PartitionKey":"p","RowKey":"r","Name":"Ada","odata.etag":"W/\"1\""}]}""", ("Content-Type", "application/json")));

        var customers = new List<Customer>();
        await foreach (var customer in tables.QueryEntitiesAsync<Customer>("customers", select: ["Name"])) customers.Add(customer);

        Assert.Equal("Ada", Assert.Single(customers).Name);
        Assert.Equal("Name", http.Last.Query("$select"));
    }

    [Fact]
    public async Task ATableHasAtMostFiveAccessPolicies() {
        var (tables, http) = Create();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            tables.SetTableAccessPolicyAsync("customers", Enumerable.Range(0, 6).Select(i => new TableSignedIdentifier($"p{i}", new TableAccessPolicy(null, null, "r")))));

        Assert.Empty(http.Requests);
    }
}

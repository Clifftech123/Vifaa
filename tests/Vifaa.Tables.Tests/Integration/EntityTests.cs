using Vifaa.Tables.Tests.TestData;

namespace Vifaa.Tables.Tests.Integration;

[Trait("Category", "Integration")]
public class EntityTests : TableIntegrationTest {
    private sealed class Measurement : TableStorageEntity {
        public double Visits { get; set; }
    }

    private Task<Customer> Read(Customer of) => Tables.GetEntityAsync<Customer>(Table, of.PartitionKey, of.RowKey);

    [Fact]
    public async Task EveryPropertyIsReadBackAsItWasSaved() {
        var saved = Data.Customer();
        saved.Notes.Add("not stored");

        await Tables.AddEntityAsync(Table, saved);
        var read = await Read(saved);

        Assert.Equal(
            (saved.Name, saved.Email, saved.Visits, saved.Score, saved.Balance, saved.Floor, saved.Ratio),
            (read.Name, read.Email, read.Visits, read.Score, read.Balance, read.Floor, read.Ratio));
        Assert.Equal((saved.Tier, saved.SessionLength, saved.JoinedOn), (read.Tier, read.SessionLength, read.JoinedOn));
        Assert.Equal(saved.Avatar!.ToArray(), read.Avatar!.ToArray());
        Assert.Empty(read.Notes);
        Assert.Equal(saved.ETag, read.ETag);
    }

    [Fact]
    public async Task AnUpdateDoesNotOverwriteANewerVersion() {
        var customer = Data.Customer();
        await Tables.AddEntityAsync(Table, customer);
        var stale = await Read(customer);
        await Tables.UpdateEntityAsync(Table, customer);
        await Tables.UpdateEntityAsync(Table, customer);

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => Tables.UpdateEntityAsync(Table, stale));

        Assert.Equal(412, error.StatusCode);
        await Tables.UpdateEntityAsync(Table, stale, "*");
    }

    [Fact]
    public async Task MissingEntitiesAreReportedBySomeMethodsAndThrownByGet() {
        Assert.Null(await Tables.GetEntityIfExistsAsync<Customer>(Table, "gh", "none"));
        Assert.False(await Tables.DeleteEntityAsync(Table, "gh", "none"));

        var error = await Assert.ThrowsAsync<AzureStorageException>(
            () => Tables.GetEntityAsync<Customer>(Table, "gh", "none"));
        Assert.Equal(404, error.StatusCode);
    }

    [Fact]
    public async Task AValueThatDoesNotFitIsReportedNotDropped() {
        await Tables.AddEntityAsync(Table, new Measurement { PartitionKey = "p", RowKey = "1", Visits = 2.7 });

        await Assert.ThrowsAsync<AzureStorageException>(() => Tables.GetEntityAsync<Customer>(Table, "p", "1"));
    }

    [Fact]
    public async Task RowsSavedByTheOldPackageStillRead() {
        // The old package stored a float as a double, and ignored [DataMember(Name = ...)].
        await Tables.AddEntityAsync(Table, new OldRow { PartitionKey = "p", RowKey = "1", Ratio = 0.1, Email = "a@example.com" });

        var read = await Tables.GetEntityAsync<Customer>(Table, "p", "1");

        Assert.Equal((0.1f, "a@example.com"), (read.Ratio, read.Email));
    }

    private sealed class OldRow : TableStorageEntity {
        public double Ratio { get; set; }
        public string? Email { get; set; }
    }
}

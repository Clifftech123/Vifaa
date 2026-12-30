using Vifaa.Tables.Tests.TestData;

namespace Vifaa.Tables.Tests.Integration;

[Trait("Category", "Integration")]
public class QueryAndTransactionTests : TableIntegrationTest {
    [Fact]
    public async Task APartitionKeyCannotChangeTheQuery() {
        await Tables.AddEntityAsync(Table, Data.Customer("alice"));
        await Tables.AddEntityAsync(Table, Data.Customer("o'neil"));

        Assert.Empty(await Tables.GetPartitionEntitiesAsync<Customer>(Table, "alice' or PartitionKey ne 'alice").ToListAsync());
        Assert.Single(await Tables.GetPartitionEntitiesAsync<Customer>(Table, "o'neil").ToListAsync());
    }

    [Fact]
    public async Task QueriesReadEveryPage() {
        foreach (var _ in Enumerable.Range(0, 5)) await Tables.AddEntityAsync(Table, Data.Customer());

        Assert.Equal(5, await Tables.QueryEntitiesAsync<Customer>(Table, maxPerPage: 2).CountAsync());
    }

    [Fact]
    public async Task ATransactionAppliesAllItsChangesOrNone() {
        var existing = Data.Customer();
        await Tables.AddEntityAsync(Table, existing);
        var added = Data.Customer();

        await Assert.ThrowsAsync<AzureStorageException>(() => Tables.SubmitTransactionAsync(Table, [
            new TableStorageTransactionAction(TableStorageTransactionActionType.Add, added),
            new TableStorageTransactionAction(TableStorageTransactionActionType.Add, existing)
        ]));
        Assert.Null(await Tables.GetEntityIfExistsAsync<Customer>(Table, added.PartitionKey, added.RowKey));

        existing.Balance = 99.99m;
        await Tables.SubmitTransactionAsync(Table, [
            new TableStorageTransactionAction(TableStorageTransactionActionType.Add, added),
            new TableStorageTransactionAction(TableStorageTransactionActionType.Update, existing)
        ]);

        Assert.Equal(99.99m, (await Tables.GetEntityAsync<Customer>(Table, existing.PartitionKey, existing.RowKey)).Balance);
        await Tables.UpdateEntityAsync(Table, added);
    }
}

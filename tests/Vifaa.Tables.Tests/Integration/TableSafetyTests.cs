using Vifaa.Tables.Models;
using Xunit;

namespace Vifaa.Tables.Tests.Integration;

[Trait("Category", "Integration")]
public class TableSafetyTests : IAsyncLifetime {
    private readonly TableClient _tables = new(StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true"));
    private readonly string _table = $"safety{Guid.NewGuid():N}";

    public Task InitializeAsync() => _tables.CreateTableIfNotExistsAsync(_table);

    public Task DisposeAsync() => _tables.DeleteTableAsync(_table);

    [Fact]
    public async Task APartitionKeyCannotChangeTheQuery() {
        await _tables.UpsertEntityAsync(_table, new TableEntity("alice", "1"));
        await _tables.UpsertEntityAsync(_table, new TableEntity("o'neil", "1"));

        Assert.Empty(await _tables.QueryByPartitionKeyAsync<TableEntity>(_table, "alice' or PartitionKey ne 'alice"));
        Assert.Single(await _tables.QueryByPartitionKeyAsync<TableEntity>(_table, "o'neil"));
    }

    [Fact]
    public async Task AnUpdateDoesNotOverwriteANewerVersion() {
        await _tables.UpsertEntityAsync(_table, new TableEntity("p", "1"));
        var stale = await _tables.GetEntityAsync<TableEntity>(_table, "p", "1");
        await _tables.UpsertEntityAsync(_table, new TableEntity("p", "1"));

        var error = await Assert.ThrowsAsync<AzureStorageException>(() => _tables.UpdateEntityAsync(_table, stale));

        Assert.Equal(412, error.StatusCode);
        await Assert.ThrowsAsync<ArgumentException>(() => _tables.UpdateEntityAsync(_table, new TableEntity("p", "1")));
    }

    [Fact]
    public async Task ValuesAreReadBackOrReportedNeverSilentlyDropped() {
        var saved = new Order {
            PartitionKey = "p", RowKey = "1", Count = 3, Total = 9.5, State = State.Paid, Price = 12.34m, Wait = TimeSpan.FromMinutes(90), Payload = BinaryData.FromString("abc"),
            PaidOn = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc)
        };
        await _tables.UpsertEntityAsync(_table, saved);

        var read = await _tables.GetEntityAsync<Order>(_table, "p", "1");

        Assert.Equal((saved.Count, saved.Total, saved.State, saved.PaidOn, saved.Price), (read.Count, read.Total, read.State, read.PaidOn, read.Price));
        Assert.Equal(saved.Wait, read.Wait);
        Assert.Equal("abc", read.Payload.ToString());
        await Assert.ThrowsAsync<AzureStorageException>(() => _tables.GetEntityAsync<WrongOrder>(_table, "p", "1"));
    }

    [Fact]
    public async Task TheSameEntityCanBeUpdatedTwice() {
        var entity = new TableEntity("p", "1");
        await _tables.InsertEntityAsync(_table, entity);

        await _tables.UpdateEntityAsync(_table, entity);
        await _tables.UpdateEntityAsync(_table, entity);
    }

    [Fact]
    public async Task DeletingAMissingTableReturnsFalse() =>
        Assert.False(await _tables.DeleteTableAsync($"{_table}x"));

    public enum State { New, Paid }

    public class Order : TableEntity {
        public int? Count { get; set; }
        public double Total { get; set; }
        public decimal Price { get; set; }
        public TimeSpan Wait { get; set; }
        public BinaryData Payload { get; set; } = BinaryData.Empty;
        public State State { get; set; }
        public DateTime PaidOn { get; set; }
    }

    public class WrongOrder : TableEntity {
        public Guid Count { get; set; }
    }
}

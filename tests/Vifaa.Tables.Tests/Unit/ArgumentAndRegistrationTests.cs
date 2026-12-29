using Microsoft.Extensions.DependencyInjection;
using Vifaa.Tables.Tests.TestData;

namespace Vifaa.Tables.Tests.Unit;

/// <summary>Bad arguments are rejected before anything is sent to Azure.</summary>
[Trait("Category", "Unit")]
public class ArgumentAndRegistrationTests {
    private static readonly TableStorageClient s_tables = new(StorageOptions.CreateFromConnectionString("UseDevelopmentStorage=true"));

    [Theory]
    [InlineData("")]
    [InlineData("1table")]
    [InlineData("a-b")]
    [InlineData("t(PartitionKey='p')")]
    public async Task BadTableNamesAreRejected(string name) =>
        await Assert.ThrowsAsync<ArgumentException>(() => s_tables.DeleteTableAsync(name));

    [Fact]
    public async Task BadEntitiesAndTransactionsAreRejected() {
        await Assert.ThrowsAsync<ArgumentException>(() => s_tables.UpdateEntityAsync("customers", new Customer()));
        await Assert.ThrowsAsync<ArgumentException>(() => s_tables.SubmitTransactionAsync("customers", []));
        await Assert.ThrowsAsync<ArgumentException>(
            () => s_tables.AddEntityAsync("customers", new Customer { JoinedOn = new DateTime(2026, 1, 1) }));
        await Assert.ThrowsAsync<ArgumentException>(
            () => s_tables.AddEntityAsync("customers", new Unsupported { PartitionKey = "p", RowKey = "1" }));
    }

    private sealed class Unsupported : TableStorageEntity {
        public List<int> Items { get; set; } = new();
    }

    [Fact]
    public void TheTableClientIsASingleton() {
        var services = new ServiceCollection();
        services.AddVifaa(options => options.Storage.ConnectionString = "UseDevelopmentStorage=true").AddTableStorage();
        using var provider = services.BuildServiceProvider();

        Assert.Same(provider.GetRequiredService<ITableStorageClient>(), provider.GetRequiredService<ITableStorageClient>());
    }
}

namespace Vifaa.Tables.Tests.Integration;

[Trait("Category", "Integration")]
public class TableTests : TableIntegrationTest {
    [Fact]
    public async Task CreatingAndDeletingReportWhetherAnythingChanged() {
        var name = $"{Table}x";

        Assert.True(await Tables.CreateTableIfNotExistsAsync(name));
        Assert.False(await Tables.CreateTableIfNotExistsAsync(name));
        Assert.True(await Tables.TableExistsAsync(name));
        Assert.True(await Tables.DeleteTableAsync(name));
        Assert.False(await Tables.DeleteTableAsync(name));
        Assert.False(await Tables.TableExistsAsync(name));
    }

    [Fact]
    public async Task TablesAreListedByName() =>
        Assert.Contains(Table, await Tables.GetTablesAsync().ToListAsync());
}

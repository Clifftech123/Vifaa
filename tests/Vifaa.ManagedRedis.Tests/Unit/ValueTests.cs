using System.Text;
using Bogus;

namespace Vifaa.ManagedRedis.Tests.Unit;

/// <summary>Reads and writes against an in-memory stand-in for the connection.</summary>
[Trait("Category", "Unit")]
public class ValueTests {
    private static readonly TimeSpan s_expiration = TimeSpan.FromMinutes(5);

    private readonly Faker _faker = new() { Random = new Randomizer(20261229) };
    private readonly FakeRedis _redis = new();

    private Product NewProduct() => new(_faker.Commerce.ProductName(), _faker.Random.Decimal(1, 500));

    [Fact]
    public async Task AStoredValueIsReadBack() {
        var product = NewProduct();
        await _redis.Client().SetValueAsync("product:1", product, s_expiration);

        var result = await _redis.Client().GetValueIfExistsAsync<Product>("product:1");

        Assert.True(result.HasValue);
        Assert.Equal(product, result.Value);
        Assert.Contains("\"name\":", (string?)_redis.Values["product:1"]);
        Assert.DoesNotContain(product.Name, result.ToString());
    }

    [Fact]
    public async Task AMissingKeyHasNoValue() {
        var result = await _redis.Client().GetValueIfExistsAsync<int>("missing");

        Assert.False(result.HasValue);
        Assert.Equal(0, result.GetValueOrDefault());
        Assert.Throws<InvalidOperationException>(() => result.Value);
        Assert.Null(await _redis.Client().GetTextIfExistsAsync("missing"));
        Assert.Null(await _redis.Client().GetBytesIfExistsAsync("missing"));
    }

    [Fact]
    public async Task StoredNullAndDefaultValuesAreFound() {
        var client = _redis.Client();
        await client.SetValueAsync<Product?>("null", null, s_expiration);
        await client.SetValueAsync("zero", 0, s_expiration);

        var stored = await client.GetValueIfExistsAsync<Product?>("null");
        var zero = await client.GetValueIfExistsAsync<int>("zero");

        Assert.True(stored.HasValue);
        Assert.Null(stored.Value);
        Assert.True(zero.HasValue);
        Assert.Equal(0, zero.Value);
    }

    [Fact]
    public async Task TextAndBytesAreStoredAsTheyAre() {
        var client = _redis.Client();
        var bytes = _faker.Random.Bytes(64);
        await client.SetTextAsync("text", "Akwaaba, ɔdɔ", s_expiration);
        await client.SetTextAsync("empty", "", s_expiration);
        await client.SetBytesAsync("bytes", bytes, s_expiration);
        await client.SetBytesAsync("no-bytes", [], s_expiration);

        Assert.Equal(Encoding.UTF8.GetBytes("Akwaaba, ɔdɔ"), await client.GetBytesIfExistsAsync("text"));
        Assert.Equal("Akwaaba, ɔdɔ", await client.GetTextIfExistsAsync("text"));
        Assert.Equal("", await client.GetTextIfExistsAsync("empty"));
        Assert.Equal(bytes, await client.GetBytesIfExistsAsync("bytes"));
        Assert.Empty((await client.GetBytesIfExistsAsync("no-bytes"))!);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(1500)]
    [InlineData(86_400_000)]
    public async Task EveryWritePassesTheExpirationOn(int milliseconds) {
        var expiration = TimeSpan.FromMilliseconds(milliseconds);
        var client = _redis.Client();

        await client.SetValueAsync("value", 1, expiration);
        await client.SetTextAsync("text", "a", expiration);
        await client.SetBytesAsync("bytes", [1], expiration);
        await client.GetOrCreateValueAsync("created", _ => Task.FromResult(1), expiration);

        Assert.Equal(4, _redis.Expirations.Count);
        Assert.All(_redis.Expirations.Values, stored => Assert.Equal(new Expiration(expiration), stored));
    }

    public static TheoryData<TimeSpan> InvalidExpirations =>
        [TimeSpan.Zero, TimeSpan.FromSeconds(-1), TimeSpan.FromTicks(9_999), TimeSpan.MaxValue, Timeout.InfiniteTimeSpan];

    [Theory]
    [MemberData(nameof(InvalidExpirations))]
    public async Task AValueWithoutARealExpirationIsRefused(TimeSpan expiration) {
        var client = _redis.Client();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>("expiration", () => client.SetValueAsync("key", 1, expiration));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>("expiration", () => client.SetTextAsync("key", "a", expiration));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>("expiration", () => client.SetBytesAsync("key", [1], expiration));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>("expiration",
            () => client.GetOrCreateValueAsync("key", _ => Task.FromResult(1), expiration));

        _redis.Database.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task MissingArgumentsAreRefused() {
        var client = _redis.Client();

        await Assert.ThrowsAsync<ArgumentException>("key", () => client.GetValueIfExistsAsync<int>(" "));
        await Assert.ThrowsAsync<ArgumentNullException>("key", () => client.DeleteValueAsync(null!));
        await Assert.ThrowsAsync<ArgumentException>("key", () => client.ValueExistsAsync(""));
        await Assert.ThrowsAsync<ArgumentNullException>("text", () => client.SetTextAsync("key", null!, s_expiration));
        await Assert.ThrowsAsync<ArgumentNullException>("bytes", () => client.SetBytesAsync("key", null!, s_expiration));
        await Assert.ThrowsAsync<ArgumentNullException>("valueFactory", () => client.GetOrCreateValueAsync<int>("key", null!, s_expiration));

        _redis.Database.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DeletingReportsWhetherThereWasAValue() {
        var client = _redis.Client();
        await client.SetValueAsync("key", 1, s_expiration);

        Assert.True(await client.ValueExistsAsync("key"));
        Assert.True(await client.DeleteValueAsync("key"));
        Assert.False(await client.ValueExistsAsync("key"));
        Assert.False(await client.DeleteValueAsync("key"));
    }

    [Theory]
    [InlineData("secret-text")]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("\"secret-text\"")]
    public async Task AValueOfAnotherTypeIsReported(string stored) {
        _redis.Values["key"] = stored;

        var error = await Assert.ThrowsAsync<AzureServiceException>(() => _redis.Client().GetValueIfExistsAsync<int>("key"));

        Assert.Equal("InvalidValue", error.ErrorCode);
        Assert.IsType<System.Text.Json.JsonException>(error.InnerException);
        Assert.DoesNotContain("secret-text", error.ToString());
    }
}

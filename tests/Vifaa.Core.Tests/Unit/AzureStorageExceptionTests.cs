using Bogus;

namespace Vifaa.Core.Tests.Unit;

[Trait("Category", "Unit")]
public class AzureStorageExceptionTests {
    [Fact]
    public void TheDetailsFromAzureAreKept() {
        var message = new Faker { Random = new Randomizer(20261229) }.Lorem.Sentence();
        var cause = new InvalidOperationException();

        var error = new AzureStorageException(message, "BlobNotFound", 404, cause);

        Assert.Equal(message, error.Message);
        Assert.Equal("BlobNotFound", error.ErrorCode);
        Assert.Equal(404, error.StatusCode);
        Assert.Same(cause, error.InnerException);
    }
}

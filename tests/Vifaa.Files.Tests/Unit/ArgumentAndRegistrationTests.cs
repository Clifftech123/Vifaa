using Microsoft.Extensions.DependencyInjection;
using Vifaa.Files.Tests.TestData;

namespace Vifaa.Files.Tests.Unit;

/// <summary>Names and paths that would reach another directory or share are rejected before anything is sent.</summary>
[Trait("Category", "Unit")]
public class ArgumentAndRegistrationTests {
    private readonly FakeFileService _azure = new();

    [Theory]
    [InlineData("tenantA/../../othershare/secret.txt")]
    [InlineData("../secret.txt")]
    [InlineData("a\\..\\secret.txt")]
    [InlineData("/report")]
    [InlineData("report/")]
    [InlineData("report.")]
    [InlineData("/")]
    public async Task PathsCannotClimbOutOrMeanSomethingElse(string path) {
        var files = _azure.Client();

        await Assert.ThrowsAsync<ArgumentException>(() => files.DeleteFileAsync("documents", path));
        await Assert.ThrowsAsync<ArgumentException>(() => files.DeleteDirectoryAsync("documents", path));
        await Assert.ThrowsAsync<ArgumentException>(() => files.CopyFileAsync("documents", "a.txt", "documents", path));

        Assert.Empty(_azure.Requests);
    }

    [Theory]
    [InlineData("documents/file.txt")]
    [InlineData("..")]
    public async Task ShareNamesCannotChangeTheRequest(string share) =>
        await Assert.ThrowsAsync<ArgumentException>(() => _azure.Client().DeleteShareAsync(share));

    [Theory]
    [InlineData(0)]
    [InlineData(102401)]
    public async Task QuotasOutsideTheAzureLimitsAreRejected(int quota) =>
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _azure.Client().SetShareQuotaAsync("documents", quota));

    [Fact]
    public async Task CopyingAFileOntoItselfIsRejected() =>
        await Assert.ThrowsAsync<ArgumentException>(
            () => _azure.Client().CopyFileAsync("documents", "a.txt", "documents", "a.txt"));

    [Fact]
    public void TheFileClientIsASingleton() {
        var services = new ServiceCollection();
        services.AddVifaa(options => {
            options.Storage.AccountName = "account";
            options.Storage.AccountKey = "a2V5";
        }).AddFileStorage();
        using var provider = services.BuildServiceProvider();

        Assert.Same(provider.GetRequiredService<IFileStorageClient>(), provider.GetRequiredService<IFileStorageClient>());
    }
}

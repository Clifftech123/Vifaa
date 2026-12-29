using Xunit;

namespace Vifaa.Files.Tests.Unit;

/// <summary>Names and paths that would reach another directory or share are rejected before anything is sent.</summary>
[Trait("Category", "Unit")]
public class PathSafetyTests {
    private static readonly FileShareClient s_files = new(StorageOptions.CreateFromAccountKey("account", "a2V5"));

    [Theory]
    [InlineData("tenantA/../../othershare/secret.txt")]
    [InlineData("../secret.txt")]
    [InlineData("a\\..\\secret.txt")]
    [InlineData("/")]
    [InlineData("report.")]
    [InlineData("folder./report")]
    public async Task PathsCannotClimbOut(string path) {
        await Assert.ThrowsAsync<ArgumentException>(() => s_files.DeleteFileAsync("myshare", path));
        await Assert.ThrowsAsync<ArgumentException>(() => s_files.DeleteDirectoryAsync("myshare", path));
        await Assert.ThrowsAsync<ArgumentException>(() => s_files.CopyFileAsync("myshare", "a.txt", "myshare", path));
    }

    [Theory]
    [InlineData("myshare/file.txt")]
    [InlineData("..")]
    public async Task ShareNamesCannotChangeTheRequest(string share) =>
        await Assert.ThrowsAsync<ArgumentException>(() => s_files.DeleteShareAsync(share));
}

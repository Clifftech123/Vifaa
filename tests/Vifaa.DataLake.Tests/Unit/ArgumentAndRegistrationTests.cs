using System.Reflection;
using Azure.Storage.Files.DataLake;
using Microsoft.Extensions.DependencyInjection;
using Vifaa.DataLake.Tests.TestData;

namespace Vifaa.DataLake.Tests.Unit;

/// <summary>Names and paths that would reach something else are rejected before anything is sent.</summary>
[Trait("Category", "Unit")]
public class ArgumentAndRegistrationTests {
    private readonly FakeDataLakeService _azure = new();

    [Theory]
    [InlineData("tenantA/../tenantB/secret.csv")]
    [InlineData("..")]
    [InlineData("./a.csv")]
    [InlineData("a\\..\\secret.csv")]
    [InlineData("/raw")]
    [InlineData("raw/")]
    [InlineData("raw//a.csv")]
    [InlineData("/")]
    [InlineData(" ")]
    public async Task PathsCannotClimbOutOrMeanSomethingElse(string path) {
        var lake = _azure.Client();

        await Assert.ThrowsAsync<ArgumentException>(() => lake.DeleteFileAsync("lake", path));
        await Assert.ThrowsAsync<ArgumentException>(() => lake.DeleteDirectoryAsync("lake", path));
        await Assert.ThrowsAsync<ArgumentException>(() => lake.UploadFileAsync("lake", path, _azure.Content()));
        await Assert.ThrowsAsync<ArgumentException>(() => lake.RenameDirectoryAsync("lake", path, "b"));
        await Assert.ThrowsAsync<ArgumentException>(() => lake.MoveFileAsync("lake", "a", "lake", path));
        Assert.Throws<ArgumentException>(() => { lake.GetPathsAsync("lake", path); });

        Assert.Empty(_azure.Requests);
    }

    [Theory]
    [InlineData("lake/raw")]
    [InlineData("..")]
    [InlineData("Lake")]
    public async Task FileSystemNamesCannotChangeTheRequest(string name) {
        await Assert.ThrowsAsync<ArgumentException>(() => _azure.Client().DeleteFileSystemAsync(name));
        await Assert.ThrowsAsync<ArgumentException>(() => _azure.Client().MoveFileAsync("lake", "a", name, "a"));

        Assert.Empty(_azure.Requests);
    }

    [Fact]
    public async Task NullAndUnreadableArgumentsAreRejected() {
        var lake = _azure.Client();
        var closed = new MemoryStream();
        closed.Dispose();

        await Assert.ThrowsAsync<ArgumentNullException>(() => lake.FileExistsAsync("lake", null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => lake.FileSystemExistsAsync(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => lake.UploadFileAsync("lake", "a", (Stream)null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => lake.UploadFileAsync("lake", "a", (byte[])null!));
        await Assert.ThrowsAsync<ArgumentException>(() => lake.UploadFileAsync("lake", "a", closed));
        Assert.Throws<ArgumentNullException>(() => DataLakeStorageClient.FromClient(null!));
        Assert.Empty(_azure.Requests);
    }

    [Theory]
    [InlineData("https://account.dfs.core.windows.net")]
    [InlineData("https://account.blob.core.windows.net")]
    public async Task EitherAddressOfTheAccountWorks(string address) {
        var lake = DataLakeStorageClient.FromClient(new DataLakeServiceClient(new Uri(address), _azure.Options()));

        await lake.CreateDirectoryIfNotExistsAsync("lake", "raw");
        await lake.OpenReadFileAsync("lake", "raw/a.csv");

        Assert.Equal(["account.dfs.core.windows.net", "account.blob.core.windows.net"], _azure.Received.Select(request => request.Uri.Host));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("https://account.dfs.core.windows.net")]
    [InlineData("https://account.blob.core.windows.net")]
    public void SettingsWithAKeyOrATokenAreAccepted(string? address) {
        var serviceUri = address == null ? null : new Uri(address);

        _ = new DataLakeStorageClient(new StorageOptions { AccountName = "account", AccountKey = "a2V5", ServiceUri = serviceUri });
        _ = new DataLakeStorageClient(new StorageOptions { AccountName = "account", SasToken = "?sv=2024-11-04&sig=abc", ServiceUri = serviceUri });
        Assert.Throws<ArgumentException>(() => new DataLakeStorageClient(new StorageOptions { AccountName = "account", ServiceUri = serviceUri }));
    }

    [Fact]
    public void TheClientIsASingletonBuiltFromTheSharedSettings() {
        var services = new ServiceCollection();
        services.AddVifaa(options => {
            options.Storage.AccountName = "account";
            options.Storage.AccountKey = "a2V5";
        }).AddDataLakeStorage();
        using var provider = services.BuildServiceProvider();

        Assert.Same(provider.GetRequiredService<IDataLakeStorageClient>(), provider.GetRequiredService<IDataLakeStorageClient>());
    }

    [Fact]
    public async Task AnSdkClientFromTheApplicationIsUsed() {
        var services = new ServiceCollection();
        services.AddVifaa().AddDataLakeStorage(_ => new DataLakeServiceClient(new Uri("https://example.dfs.core.windows.net"), _azure.Options()));
        using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<IDataLakeStorageClient>().DeleteFileAsync("lake", "a.csv");

        Assert.Equal("example.dfs.core.windows.net", Assert.Single(_azure.Changes).Uri.Host);
    }

    [Fact]
    public void WrongSettingsFailAtStartup() =>
        Assert.ThrowsAny<ArgumentException>(() => new ServiceCollection().AddVifaa(_ => { }).AddDataLakeStorage());

    // Large settings use the Azure SDK's own types, as Vifaa.Blobs does. Everything else stays free of them.
    private static readonly string[] s_settingsTypes = [
        "FileSystemAccessPolicy", "DataLakeSignedIdentifier", "PublicAccessType", "DataLakeServiceProperties",
        "PathAccessControl", "PathAccessControlItem", "RemovePathAccessControlItem", "PathHttpHeaders",
        "DataLakeQueryOptions", "AccountSasPermissions", "AccountSasResourceTypes"];

    [Fact]
    public void OnlyLargeSettingsUseAzureTypes() {
        var types = typeof(IDataLakeStorageClient).GetMethods()
            .SelectMany(method => method.GetParameters().Select(parameter => parameter.ParameterType).Append(method.ReturnType))
            .Concat(typeof(IDataLakeStorageClient).Assembly.GetExportedTypes()
                .Where(type => type.Namespace == "Vifaa.DataLake.Models")
                .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(property => property.PropertyType)));

        Assert.DoesNotContain(types, type => type.ToString().Contains("Azure.") && !s_settingsTypes.Any(name => type.ToString().Contains(name)));
    }
}

using Vifaa.Blobs;
using Vifaa.Tables;
using Vifaa.Files;
using Vifaa.Queues;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Files.Shares;
using Azure.Storage.Queues;
using Microsoft.Extensions.DependencyInjection;

namespace Vifaa.Core.Tests.Unit;

[Trait("Category", "Unit")]
public class VifaaRegistrationTests {
    private const string Local = "UseDevelopmentStorage=true";

    [Fact]
    public void NativeClientsAndWrappersAreReusable() {
        var services = new ServiceCollection();
        var native = new BlobServiceClient(Local);
        services.AddSingleton(native);
        services.AddVifaa().AddBlobStorage(_ => throw new InvalidOperationException())
            .AddQueueStorage(_ => new QueueServiceClient(Local))
            .AddTableStorage(_ => new TableServiceClient(Local))
            .AddFileStorage(_ => new ShareServiceClient(new Uri("https://example.file.core.windows.net")));
        using var provider = services.BuildServiceProvider();
        Assert.Same(native, provider.GetRequiredService<BlobServiceClient>());
        Assert.Same(provider.GetRequiredService<IBlobStorageClient>(), provider.GetRequiredService<IBlobStorageClient>());
        Assert.NotNull(provider.GetRequiredService<IQueueStorageClient>());
        Assert.NotNull(provider.GetRequiredService<ITableStorageClient>());
        Assert.NotNull(provider.GetRequiredService<IFileStorageClient>());
    }

    [Fact]
    public void SelectingOneModuleDoesNotRegisterOthers() {
        var services = new ServiceCollection();
        services.AddVifaa().AddTableStorage(_ => new TableServiceClient(Local));
        using var provider = services.BuildServiceProvider();
        Assert.Null(provider.GetService<IBlobStorageClient>());
        Assert.NotNull(provider.GetRequiredService<ITableStorageClient>());
    }

    [Fact]
    public void InvalidRetryLimitsFailBeforeUse() {
        var options = StorageOptions.CreateFromConnectionString(Local);
        var retry = new VifaaRetryOptions { MaxRetryAttempts = -1 };
        Assert.Throws<ArgumentException>(() => new BlobStorageClient(options, retry));
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa(vifaa => vifaa.Retry = retry));
    }

    [Fact]
    public void RejectsInsecureCustomEndpoint() {
        var options = StorageOptions.CreateFromSasToken("example", "synthetic");
        options.ServiceUri = new Uri("http://example.invalid");
        Assert.Throws<ArgumentException>(options.Validate);
    }

    [Fact]
    public void OneConfigurationConnectsEveryStorageClient() {
        var services = new ServiceCollection();
        services.AddVifaa(options => {
            options.Storage.AccountName = "example";
            options.Storage.SasToken = "synthetic";
        }).AddBlobStorage().AddQueueStorage().AddTableStorage().AddFileStorage();
        using var provider = services.BuildServiceProvider();
        Assert.NotNull(provider.GetRequiredService<IBlobStorageClient>());
        Assert.NotNull(provider.GetRequiredService<IQueueStorageClient>());
        Assert.NotNull(provider.GetRequiredService<ITableStorageClient>());
        Assert.NotNull(provider.GetRequiredService<IFileStorageClient>());
    }

    [Fact]
    public void SdkClientWinsOverSharedConfiguration() {
        var services = new ServiceCollection();
        services.AddVifaa(options => options.Storage.ConnectionString = Local)
            .AddBlobStorage(_ => new BlobServiceClient(new Uri("https://own.blob.core.windows.net")));
        using var provider = services.BuildServiceProvider();
        var uri = provider.GetRequiredService<IBlobStorageClient>().GetBlobUri("container", "blob");
        Assert.Equal("own.blob.core.windows.net", uri.Host);
    }

    [Fact]
    public void MissingSettingsFailAtStartup() =>
        Assert.ThrowsAny<ArgumentException>(() => new ServiceCollection().AddVifaa(_ => { }).AddBlobStorage());

    [Fact]
    public void SharedServiceUriIsRejected() =>
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddVifaa(options => {
            options.Storage.AccountName = "example";
            options.Storage.SasToken = "synthetic";
            options.Storage.ServiceUri = new Uri("https://example.blob.core.windows.net");
        }));

    [Fact]
    public void MissingConnectionExplainsWhatToDo() {
        var services = new ServiceCollection();
        services.AddVifaa().AddBlobStorage();
        using var provider = services.BuildServiceProvider();
        var error = Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IBlobStorageClient>());
        Assert.Contains("AddVifaa(options", error.Message);
    }

    [Fact]
    public void RetriesAloneNeedNoStorageSettings() {
        var services = new ServiceCollection();
        services.AddVifaa(options => options.Retry.MaxRetryAttempts = 5);
        using var provider = services.BuildServiceProvider();
        Assert.Equal(5, provider.GetRequiredService<VifaaOptions>().Retry.MaxRetryAttempts);
    }
}

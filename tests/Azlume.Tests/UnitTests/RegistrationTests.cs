using Azlume.Blobs;
using Azlume.Core.Domain.Abstractions;
using Azlume.Core.Domain.Models;
using Azlume.Files;
using Azlume.Queues;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Files.Shares;
using Azure.Storage.Queues;
using Microsoft.Extensions.DependencyInjection;

namespace Azlume.Tests.UnitTests;

[Trait("Category", "Unit")]
public class RegistrationTests {
    private const string Local = "UseDevelopmentStorage=true";

    [Fact]
    public void NativeClientsAndWrappersAreReusable() {
        var services = new ServiceCollection();
        var native = new BlobServiceClient(Local);
        services.AddSingleton(native);
        services.AddAzlume().AddBlobs(_ => throw new InvalidOperationException())
            .AddQueues(_ => new QueueServiceClient(Local))
            .AddTables(_ => new TableServiceClient(Local))
            .AddFiles(_ => new ShareServiceClient(new Uri("https://example.file.core.windows.net")));
        using var provider = services.BuildServiceProvider();
        Assert.Same(native, provider.GetRequiredService<BlobServiceClient>());
        Assert.Same(provider.GetRequiredService<IBlobClient>(), provider.GetRequiredService<IBlobClient>());
        Assert.NotNull(provider.GetRequiredService<IQueueClient>());
        Assert.NotNull(provider.GetRequiredService<ITableClient>());
        Assert.NotNull(provider.GetRequiredService<IFileShareClient>());
    }

    [Fact]
    public void SelectingOneModuleDoesNotRegisterOthers() {
        var services = new ServiceCollection();
        services.AddAzlume().AddTables(_ => new TableServiceClient(Local));
        using var provider = services.BuildServiceProvider();
        Assert.Null(provider.GetService<IBlobClient>());
        Assert.NotNull(provider.GetRequiredService<ITableClient>());
    }

    [Fact]
    public void InvalidRetryLimitsFailBeforeUse() {
        var options = StorageOptions.CreateFromConnectionString(Local);
        options.RetryOptions.MaxRetryAttempts = -1;
        Assert.Throws<ArgumentException>(() => new AzureBlobClient(options));
    }

    [Fact]
    public void RejectsInsecureCustomEndpoint() {
        var options = StorageOptions.CreateFromSasToken("example", "synthetic");
        options.ServiceUri = new Uri("http://example.invalid");
        Assert.Throws<ArgumentException>(options.Validate);
    }
}

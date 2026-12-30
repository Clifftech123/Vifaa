using Azure.Storage.Blobs;
using Microsoft.Extensions.DependencyInjection;

namespace Vifaa.Blobs.Tests.Unit;

[Trait("Category", "Unit")]
public class RegistrationTests {
    [Fact]
    public void TheBlobClientIsASingletonBuiltFromTheSharedSettings() {
        var services = new ServiceCollection();
        services.AddVifaa(options => options.Storage.ConnectionString = "UseDevelopmentStorage=true").AddBlobStorage();
        using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredService<IBlobStorageClient>();

        Assert.Same(client, provider.GetRequiredService<IBlobStorageClient>());
    }

    [Fact]
    public void AnSdkClientFromTheApplicationIsUsed() {
        var services = new ServiceCollection();
        services.AddVifaa().AddBlobStorage(_ => new BlobServiceClient(new Uri("https://example.blob.core.windows.net")));
        using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredService<IBlobStorageClient>();

        Assert.Equal("example.blob.core.windows.net", client.GetBlobUri("reports", "a").Host);
    }
}

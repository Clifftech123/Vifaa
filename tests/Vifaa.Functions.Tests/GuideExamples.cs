using Azure.Security.KeyVault.Secrets;
using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Hosting;

namespace Vifaa.Functions.Tests;

/// <summary>The examples of docs/functions.md and the README. They are compiled, not run.</summary>
internal static class GuideExamples {
    internal static void ServiceBus(string[] args) {
        var builder = FunctionsApplication.CreateBuilder(args);

        builder.Services.AddVifaa()
            .AddClientFromConnection(builder.Configuration, "OrdersBus", connection => connection.IsIdentityBased
                ? new ServiceBusClient(connection.GetSetting("fullyQualifiedNamespace"), connection.Credential)
                : new ServiceBusClient(connection.ConnectionString))
            .AddServiceBusMessaging();

        builder.Build().Run();
    }

    internal static void Others(FunctionsApplicationBuilder builder) {
        builder.Services.AddVifaa()
            .AddClientFromConnection(builder.Configuration, "Vault",
                connection => new SecretClient(connection.GetEndpoint("vaultUri"), connection.Credential))
            .AddKeyVaultSecrets();

        builder.Services.AddVifaa()
            .AddClientFromConnection(builder.Configuration, "Uploads", connection => connection.IsIdentityBased
                ? new BlobServiceClient(connection.GetEndpoint("blobServiceUri"), connection.Credential)
                : new BlobServiceClient(connection.ConnectionString))
            .AddBlobStorage();

        builder.AddVifaa("StorageConnection", options => options.Retry = VifaaRetryOptions.Aggressive)
            .AddBlobStorage()
            .AddQueueStorage();
    }
}

using System;
using Azure.Storage.Blobs;
using Vifaa.Blobs;

namespace Vifaa;

/// <summary>Register Azure Blobs with the application service collection.</summary>
public static class BlobsRegistration {
    /// <summary>Connect with the options passed to AddVifaa, a registered SDK client, or the supplied factory. An SDK client wins over the options.</summary>
    public static VifaaBuilder AddBlobs(this VifaaBuilder builder, Func<IServiceProvider, BlobServiceClient> factory = null) =>
        builder.AddStorageClient<BlobServiceClient, IBlobClient>(factory,
            Vifaa.Blobs.AzureBlobClient.FromClient, options => new Vifaa.Blobs.AzureBlobClient(options.Storage, options.Retry));
}

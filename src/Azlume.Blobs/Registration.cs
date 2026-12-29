using System;
using Azure.Storage.Blobs;
using Azlume.Blobs;

namespace Azlume;

/// <summary>Register Azure Blobs with the application service collection.</summary>
public static class BlobsRegistration {
    /// <summary>Reuse a registered SDK client or supply a singleton factory.</summary>
    public static AzlumeBuilder AddBlobs(this AzlumeBuilder builder, Func<IServiceProvider, BlobServiceClient> factory = null) =>
        builder.AddClient<BlobServiceClient, IBlobClient>(factory, Azlume.Blobs.AzureBlobClient.FromClient);
}

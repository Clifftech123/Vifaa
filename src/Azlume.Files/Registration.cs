using System;
using Azure.Storage.Files.Shares;
using Azlume.Files;

namespace Azlume;

/// <summary>Register Azure Files with the application service collection.</summary>
public static class FilesRegistration {
    /// <summary>Reuse a registered SDK client or supply a singleton factory.</summary>
    public static AzlumeBuilder AddFiles(this AzlumeBuilder builder, Func<IServiceProvider, ShareServiceClient> factory = null) =>
        builder.AddClient<ShareServiceClient, IFileShareClient>(factory, Azlume.Files.FileShareClient.FromClient);
}

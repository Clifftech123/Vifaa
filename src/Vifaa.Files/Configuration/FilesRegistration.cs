using System;
using Azure.Storage.Files.Shares;
using Vifaa.Files;

namespace Vifaa;

/// <summary>Register Azure Files with the application service collection.</summary>
public static class FilesRegistration {
    /// <summary>Connect with the options passed to AddVifaa, a registered SDK client, or the supplied factory. An SDK client wins over the options.</summary>
    public static VifaaBuilder AddFiles(this VifaaBuilder builder, Func<IServiceProvider, ShareServiceClient> factory = null) =>
        builder.AddStorageClient<ShareServiceClient, IFileShareClient>(factory,
            Vifaa.Files.FileShareClient.FromClient, options => new Vifaa.Files.FileShareClient(options.Storage, options.Retry));
}

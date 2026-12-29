namespace Vifaa.Blobs.Internal;

/// <summary>Describes a SAS link for the Azure SDK to sign.</summary>
internal static class BlobSasBuilderFactory {
    // Starting slightly in the past tolerates clock differences between machines.
    private static readonly TimeSpan s_clockSkew = TimeSpan.FromMinutes(5);

    internal static BlobSasBuilder Create(string containerName, string? blobName, TimeSpan expiresIn, BlobAccessPermissions permissions, bool httpsOnly) {
        if (expiresIn <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiresIn), "The link has to expire in the future.");
        if (permissions == BlobAccessPermissions.None)
            throw new ArgumentException("Grant at least one permission.", nameof(permissions));

        var now = DateTimeOffset.UtcNow;
        var builder = new BlobSasBuilder {
            BlobContainerName = containerName,
            BlobName = blobName,
            Resource = blobName == null ? "c" : "b",
            StartsOn = now - s_clockSkew,
            ExpiresOn = now + expiresIn,
            // The local emulator uses plain HTTP. Real accounts should never send a link that way.
            Protocol = httpsOnly ? SasProtocol.Https : SasProtocol.HttpsAndHttp
        };
        builder.SetPermissions(permissions.ToSasPermissions());
        return builder;
    }
}

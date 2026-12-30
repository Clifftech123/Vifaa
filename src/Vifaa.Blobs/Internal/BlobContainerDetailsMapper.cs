namespace Vifaa.Blobs.Internal;

/// <summary>Turns what the Azure SDK returns for a container into <see cref="BlobContainerDetails"/>.</summary>
internal static class BlobContainerDetailsMapper {
    /// <summary>Maps the response of a properties request.</summary>
    internal static BlobContainerDetails ToBlobContainerDetails(BlobContainerProperties properties, string containerName) => new BlobContainerDetails {
        Name = containerName,
        ETag = properties.ETag.ToString(),
        LastModified = properties.LastModified,
        LeaseState = properties.LeaseState?.ToString(),
        LeaseStatus = properties.LeaseStatus?.ToString(),
        HasImmutabilityPolicy = properties.HasImmutabilityPolicy.GetValueOrDefault(),
        HasLegalHold = properties.HasLegalHold.GetValueOrDefault(),
        Metadata = properties.Metadata.ToCaseInsensitiveDictionary()
    };
}

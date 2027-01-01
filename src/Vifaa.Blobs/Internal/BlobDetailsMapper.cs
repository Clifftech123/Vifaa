namespace Vifaa.Blobs.Internal;

/// <summary>Turns what the Azure SDK returns for a blob into <see cref="BlobDetails"/>.</summary>
internal static class BlobDetailsMapper {
    /// <summary>Maps one entry of a container listing.</summary>
    internal static BlobDetails ToBlobDetails(BlobItem blob, string containerName) => new BlobDetails {
        Name = blob.Name,
        ContainerName = containerName,
        Size = blob.Properties.ContentLength.GetValueOrDefault(),
        ContentType = blob.Properties.ContentType,
        ContentHash = ToBase64(blob.Properties.ContentHash),
        CreatedOn = blob.Properties.CreatedOn,
        LastModified = blob.Properties.LastModified,
        ETag = blob.Properties.ETag?.ToString(),
        BlobType = blob.Properties.BlobType?.ToString(),
        AccessTier = blob.Properties.AccessTier?.ToString(),
        ArchiveStatus = blob.Properties.ArchiveStatus?.ToString(),
        Metadata = blob.Metadata.ToCaseInsensitiveDictionary(),
        CacheControl = blob.Properties.CacheControl,
        ContentEncoding = blob.Properties.ContentEncoding,
        ContentLanguage = blob.Properties.ContentLanguage,
        ContentDisposition = blob.Properties.ContentDisposition,
        VersionId = blob.VersionId,
        IsLatestVersion = blob.IsLatestVersion,
        IsDeleted = blob.Deleted,
        LeaseState = blob.Properties.LeaseState?.ToString().ToLowerInvariant(),
        TagCount = (int)blob.Properties.TagCount.GetValueOrDefault(),
        HasLegalHold = blob.Properties.HasLegalHold,
        ImmutableUntil = blob.Properties.ImmutabilityPolicy?.ExpiresOn,
        IsSealed = blob.Properties.IsSealed.GetValueOrDefault(),
        CopyId = blob.Properties.CopyId,
        CopyStatus = blob.Properties.CopyStatus?.ToString().ToLowerInvariant(),
        CopyStatusDescription = blob.Properties.CopyStatusDescription
    };

    /// <summary>Maps the response of a properties request.</summary>
    internal static BlobDetails ToBlobDetails(BlobProperties properties, string containerName, string blobName) => new BlobDetails {
        Name = blobName,
        ContainerName = containerName,
        Size = properties.ContentLength,
        ContentType = properties.ContentType,
        ContentHash = ToBase64(properties.ContentHash),
        CreatedOn = properties.CreatedOn,
        LastModified = properties.LastModified,
        ETag = properties.ETag.ToString(),
        BlobType = properties.BlobType.ToString(),
        AccessTier = properties.AccessTier,
        ArchiveStatus = properties.ArchiveStatus,
        Metadata = properties.Metadata.ToCaseInsensitiveDictionary(),
        CacheControl = properties.CacheControl,
        ContentEncoding = properties.ContentEncoding,
        ContentLanguage = properties.ContentLanguage,
        ContentDisposition = properties.ContentDisposition,
        VersionId = properties.VersionId,
        IsLatestVersion = properties.VersionId == null ? null : properties.IsLatestVersion,
        LeaseState = properties.LeaseState.ToString().ToLowerInvariant(),
        TagCount = (int)properties.TagCount,
        HasLegalHold = properties.HasLegalHold,
        ImmutableUntil = properties.ImmutabilityPolicy?.ExpiresOn,
        IsSealed = properties.IsSealed,
        CopyId = properties.CopyId,
        CopyStatus = string.IsNullOrEmpty(properties.CopyId) ? null : properties.BlobCopyStatus?.ToString().ToLowerInvariant(),
        CopyStatusDescription = properties.CopyStatusDescription
    };

    private static string? ToBase64(byte[]? hash) => hash == null ? null : Convert.ToBase64String(hash);
}

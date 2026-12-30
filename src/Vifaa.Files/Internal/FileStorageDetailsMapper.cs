namespace Vifaa.Files.Internal;

/// <summary>Turns file properties into <see cref="FileStorageDetails"/>.</summary>
internal static class FileStorageDetailsMapper {
    /// <summary>Maps the properties of one file.</summary>
    internal static FileStorageDetails ToFileStorageDetails(ShareFileProperties properties, string shareName, string path) => new FileStorageDetails {
        ShareName = shareName,
        Path = path,
        Size = properties.ContentLength,
        ContentType = properties.ContentType,
        ContentHash = properties.ContentHash == null ? null : Convert.ToBase64String(properties.ContentHash),
        CreatedOn = properties.SmbProperties?.FileCreatedOn,
        LastModified = properties.LastModified,
        ETag = properties.ETag.ToString(),
        Metadata = new Dictionary<string, string>(properties.Metadata, StringComparer.OrdinalIgnoreCase)
    };
}

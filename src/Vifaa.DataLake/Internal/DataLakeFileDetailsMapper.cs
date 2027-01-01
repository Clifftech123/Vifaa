namespace Vifaa.DataLake.Internal;

/// <summary>Turns file properties into <see cref="DataLakeFileDetails"/>.</summary>
internal static class DataLakeFileDetailsMapper {
    /// <summary>Maps the properties of one file.</summary>
    internal static DataLakeFileDetails ToDataLakeFileDetails(PathProperties properties, string fileSystemName, string path) => new DataLakeFileDetails {
        FileSystemName = fileSystemName,
        Path = path,
        Size = properties.ContentLength,
        ContentType = properties.ContentType,
        ContentHash = properties.ContentHash == null ? null : Convert.ToBase64String(properties.ContentHash),
        CreatedOn = properties.CreatedOn,
        LastModified = properties.LastModified,
        ETag = properties.ETag.ToString(),
        AccessTier = properties.AccessTier,
        Metadata = new Dictionary<string, string>(properties.Metadata, StringComparer.OrdinalIgnoreCase),
        Owner = properties.Owner,
        Group = properties.Group,
        Permissions = properties.Permissions,
        CacheControl = properties.CacheControl,
        ContentEncoding = properties.ContentEncoding,
        ContentLanguage = properties.ContentLanguage,
        ContentDisposition = properties.ContentDisposition,
        LeaseState = properties.LeaseState.ToString().ToLowerInvariant(),
        // Azure reports "no expiry" as the minimum date.
        ExpiresOn = properties.ExpiresOn == default ? null : properties.ExpiresOn
    };
}

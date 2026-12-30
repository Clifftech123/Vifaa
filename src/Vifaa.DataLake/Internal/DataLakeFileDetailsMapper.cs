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
        Metadata = new Dictionary<string, string>(properties.Metadata, StringComparer.OrdinalIgnoreCase)
    };
}

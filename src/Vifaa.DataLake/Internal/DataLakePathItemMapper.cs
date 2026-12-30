namespace Vifaa.DataLake.Internal;

/// <summary>Turns a listing entry into a <see cref="DataLakePathItem"/>.</summary>
internal static class DataLakePathItemMapper {
    /// <summary>Maps one entry. Azure gives its full path as the name.</summary>
    internal static DataLakePathItem ToDataLakePathItem(PathItem item) {
        var isDirectory = item.IsDirectory == true;
        return new DataLakePathItem {
            Name = item.Name.Substring(item.Name.LastIndexOf('/') + 1),
            Path = item.Name,
            IsDirectory = isDirectory,
            Size = isDirectory ? null : item.ContentLength,
            LastModified = item.LastModified,
            ETag = item.ETag.ToString()
        };
    }
}

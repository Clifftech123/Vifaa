namespace Vifaa.Files.Internal;

/// <summary>Turns a listing entry into a <see cref="FileStorageItem"/>.</summary>
internal static class FileStorageItemMapper {
    /// <summary>Maps an entry found in the directory <paramref name="parent"/>.</summary>
    internal static FileStorageItem ToFileStorageItem(ShareFileItem item, string parent) => new FileStorageItem {
        Name = item.Name,
        Path = parent + item.Name,
        IsDirectory = item.IsDirectory,
        Size = item.IsDirectory ? null : item.FileSize
    };
}

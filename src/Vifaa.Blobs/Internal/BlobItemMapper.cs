using System;
using System.Collections.Generic;
using System.Linq;
using Vifaa.Blobs.Models;

namespace Vifaa.Blobs.Internal;

/// <summary>Turns Azure SDK blob data into <see cref="BlobItem"/>.</summary>
internal static class BlobItemMapper {
    /// <summary>
    /// Maps Azure SDK BlobItem to custom BlobItem model.
    /// </summary>
    internal static BlobItem FromListing(Azure.Storage.Blobs.Models.BlobItem blobItem, string containerName) {
        return new BlobItem {
            Name = blobItem.Name,
            Container = containerName,
            Size = blobItem.Properties.ContentLength.GetValueOrDefault(),
            ContentType = blobItem.Properties.ContentType,
            ContentMD5 = blobItem.Properties.ContentHash != null ? Convert.ToBase64String(blobItem.Properties.ContentHash) : null,
            CreatedOn = blobItem.Properties.CreatedOn,
            LastModified = blobItem.Properties.LastModified,
            ETag = blobItem.Properties.ETag?.ToString(),
            Metadata = blobItem.Metadata?.ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.OrdinalIgnoreCase) ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
            IsDirectory = false,
            BlobType = blobItem.Properties.BlobType?.ToString()
        };
    }

    /// <summary>Maps the properties of a single blob.</summary>
    internal static BlobItem FromProperties(Azure.Storage.Blobs.Models.BlobProperties properties, string containerName, string blobName) {
        return new BlobItem {
            Name = blobName,
            Container = containerName,
            Size = properties.ContentLength,
            ContentType = properties.ContentType,
            ContentMD5 = properties.ContentHash != null ? Convert.ToBase64String(properties.ContentHash) : null,
            CreatedOn = properties.CreatedOn,
            LastModified = properties.LastModified,
            ETag = properties.ETag.ToString(),
            Metadata = new Dictionary<string, string>(properties.Metadata, StringComparer.OrdinalIgnoreCase),
            IsDirectory = false,
            BlobType = properties.BlobType.ToString()
        };
    }
}

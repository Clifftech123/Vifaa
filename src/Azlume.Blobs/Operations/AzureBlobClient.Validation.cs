using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Azlume.Core;
using Azlume.Core.Domain.Models;
using BlobSasPermissions = Azure.Storage.Sas.BlobSasPermissions;

namespace Azlume.Blobs;

public partial class AzureBlobClient {
    /// <summary>
    /// Validates that the blob name is not null or empty.
    /// </summary>
    /// <param name="blobName">The blob name to validate.</param>
    /// <exception cref="ArgumentException">Thrown when the blob name is null or empty.</exception>
    private static void ValidateBlobName(string blobName) {
        if (string.IsNullOrWhiteSpace(blobName)) {
            throw new ArgumentException("Blob name cannot be null or empty.", nameof(blobName));
        }
    }

    /// <summary>
    /// Validates that the container name is not null or empty.
    /// </summary>
    /// <param name="containerName">The container name to validate.</param>
    /// <exception cref="ArgumentException">Thrown when the container name is null or empty.</exception>
    private static void ValidateContainerName(string containerName) {
        if (string.IsNullOrWhiteSpace(containerName)) {
            throw new ArgumentException("Container name cannot be null or empty.", nameof(containerName));
        }
    }
}

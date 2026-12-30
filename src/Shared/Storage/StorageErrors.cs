#nullable disable
using Azure;

namespace Vifaa;

/// <summary>Converts Azure SDK failures into <see cref="AzureStorageException"/>.</summary>
internal static class StorageErrors {
    internal static AzureStorageException From(RequestFailedException error, string message) =>
        new AzureStorageException(message, error.ErrorCode, error.Status, error);
}

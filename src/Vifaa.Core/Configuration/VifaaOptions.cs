namespace Vifaa;

/// <summary>
/// The settings an application passes to AddVifaa. Settings for a single service live in that service's package.
/// </summary>
public class VifaaOptions {
    /// <summary>
    /// Retries, shared by every Vifaa client that Vifaa connects.
    /// </summary>
    public RetryOptions Retry { get; set; } = RetryOptions.Default;

    /// <summary>
    /// The storage account used by Blobs, Queues, Tables and Files.
    /// </summary>
    public StorageOptions Storage { get; set; } = new StorageOptions();
}

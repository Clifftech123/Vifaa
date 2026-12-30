namespace Vifaa;

/// <summary>
/// The settings an application passes to <c>AddVifaa</c>. Settings for a single service live in that
/// service's package.
/// </summary>
public class VifaaOptions {
    /// <summary>How failed requests are retried. It applies to every client that Vifaa connects.</summary>
    public VifaaRetryOptions Retry { get; set; } = VifaaRetryOptions.Default;

    /// <summary>The storage account used by Blobs, Queues, Tables, Files and Data Lake.</summary>
    public StorageOptions Storage { get; set; } = new StorageOptions();
}

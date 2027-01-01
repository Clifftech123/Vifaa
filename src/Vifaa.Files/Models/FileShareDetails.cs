namespace Vifaa.Files.Models;

/// <summary>The properties and metadata of a file share.</summary>
public class FileShareDetails {
    /// <summary>The name of the share.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The most the share can hold, in GiB.</summary>
    public int? QuotaInGigabytes { get; set; }

    /// <summary>The access tier, such as <c>Hot</c>, <c>Cool</c> or <c>TransactionOptimized</c>. Premium shares have none.</summary>
    public string? AccessTier { get; set; }

    /// <summary>The file protocols the share serves, such as <c>SMB</c> or <c>NFS</c>.</summary>
    public string? Protocols { get; set; }

    /// <summary>The input and output operations per second provisioned for a premium or provisioned share.</summary>
    public int? ProvisionedIops { get; set; }

    /// <summary>The bandwidth provisioned for a premium or provisioned share, in MiB per second.</summary>
    public int? ProvisionedBandwidthMiBps { get; set; }

    /// <summary>Whether the share is leased, such as <c>available</c> or <c>leased</c>.</summary>
    public string? LeaseState { get; set; }

    /// <summary>When the share or its properties last changed.</summary>
    public DateTimeOffset? LastModified { get; set; }

    /// <summary>Identifies this version of the share's properties.</summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>Name and value pairs stored with the share. Keys ignore case.</summary>
    public IDictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}

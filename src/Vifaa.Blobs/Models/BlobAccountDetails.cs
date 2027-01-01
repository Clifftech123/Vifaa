namespace Vifaa.Blobs.Models;

/// <summary>The kind of a storage account.</summary>
public class BlobAccountDetails {
    /// <summary>The SKU, such as <c>Standard_LRS</c>.</summary>
    public string? SkuName { get; set; }

    /// <summary>The account kind, such as <c>StorageV2</c>.</summary>
    public string? AccountKind { get; set; }

    /// <summary>Whether the account has a hierarchical namespace, as Data Lake Storage uses.</summary>
    public bool IsHierarchicalNamespaceEnabled { get; set; }
}

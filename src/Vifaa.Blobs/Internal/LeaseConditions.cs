namespace Vifaa.Blobs.Internal;

/// <summary>Builds the request conditions that carry a lease ID, or none when there is no lease.</summary>
internal static class LeaseConditions {
    internal static BlobRequestConditions? ForBlob(string? leaseId) =>
        leaseId == null ? null : new BlobRequestConditions { LeaseId = leaseId };

    internal static AppendBlobRequestConditions? ForAppend(string? leaseId) =>
        leaseId == null ? null : new AppendBlobRequestConditions { LeaseId = leaseId };

    internal static PageBlobRequestConditions? ForPages(string? leaseId) =>
        leaseId == null ? null : new PageBlobRequestConditions { LeaseId = leaseId };
}

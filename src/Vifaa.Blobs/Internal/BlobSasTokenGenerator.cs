using System;
using Azure.Storage;
using Azure.Storage.Sas;
using AzureSasPermissions = Azure.Storage.Sas.BlobSasPermissions;
using BlobSasPermissions = Vifaa.Blobs.Models.BlobSasPermissions;

namespace Vifaa.Blobs.Internal;

/// <summary>Signs SAS tokens with the storage account key.</summary>
internal sealed class BlobSasTokenGenerator {
    // Starting slightly in the past tolerates clock differences between machines.
    private static readonly TimeSpan ClockSkew = TimeSpan.FromMinutes(5);

    private readonly string _accountName;
    private readonly string _accountKey;

    internal BlobSasTokenGenerator(string accountName, string accountKey) {
        _accountName = accountName;
        _accountKey = accountKey;
    }

    internal string ForBlob(string containerName, string blobName, TimeSpan expiresIn, BlobSasPermissions permissions) =>
        Sign(new BlobSasBuilder { BlobContainerName = containerName, BlobName = blobName, Resource = "b" }, expiresIn, permissions);

    internal string ForContainer(string containerName, TimeSpan expiresIn, BlobSasPermissions permissions) =>
        Sign(new BlobSasBuilder { BlobContainerName = containerName, Resource = "c" }, expiresIn, permissions);

    private string Sign(BlobSasBuilder sasBuilder, TimeSpan expiresIn, BlobSasPermissions permissions) {
        if (string.IsNullOrWhiteSpace(_accountName) || string.IsNullOrWhiteSpace(_accountKey)) {
            throw new InvalidOperationException("Account name and key are required to generate SAS tokens.");
        }

        var now = DateTimeOffset.UtcNow;
        sasBuilder.StartsOn = now - ClockSkew;
        sasBuilder.ExpiresOn = now + expiresIn;
        sasBuilder.SetPermissions(ToAzurePermissions(permissions));

        return sasBuilder.ToSasQueryParameters(new StorageSharedKeyCredential(_accountName, _accountKey)).ToString();
    }

    private static AzureSasPermissions ToAzurePermissions(BlobSasPermissions permissions) {
        AzureSasPermissions azurePermissions = default;

        if (permissions.HasFlag(BlobSasPermissions.Read)) azurePermissions |= AzureSasPermissions.Read;
        if (permissions.HasFlag(BlobSasPermissions.Add)) azurePermissions |= AzureSasPermissions.Add;
        if (permissions.HasFlag(BlobSasPermissions.Create)) azurePermissions |= AzureSasPermissions.Create;
        if (permissions.HasFlag(BlobSasPermissions.Write)) azurePermissions |= AzureSasPermissions.Write;
        if (permissions.HasFlag(BlobSasPermissions.Delete)) azurePermissions |= AzureSasPermissions.Delete;
        if (permissions.HasFlag(BlobSasPermissions.List)) azurePermissions |= AzureSasPermissions.List;

        return azurePermissions;
    }
}

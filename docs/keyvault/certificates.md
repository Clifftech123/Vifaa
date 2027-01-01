# Create and manage certificates

This article shows how to create certificates, follow and finish their creation, import, download and list them, and change their policy and properties.

## Prerequisites

- The `Vifaa.KeyVault` package, with `IKeyVaultCertificateClient` registered as shown in the [Azure Key Vault overview](index.md). In the examples, `certificates` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultCertificateClient
using Vifaa.KeyVault.Models;
```

## Set up the certificate client

`IKeyVaultCertificateClient` creates, imports, renews and downloads certificates. Policies, issuers and contacts use the Azure SDK types.

```csharp
using Azure.Security.KeyVault.Certificates; // CertificatePolicy, CertificateIssuer, CertificateContact

builder.Services.AddVifaa()
    .AddKeyVaultCertificates(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"));
```

## Create a certificate

`CreateCertificateAsync` creates a certificate, or a new version of one. A self-signed one is ready in seconds; one from a certificate authority can take much longer. By default it waits until the operation ends.

```csharp
var policy = new CertificatePolicy(WellKnownIssuerNames.Self, "CN=api.contoso.com") { ValidityInMonths = 12 };
KeyVaultCertificateOperationDetails operation = await certificates.CreateCertificateAsync("api-tls", policy);
Console.WriteLine(operation.Status);
```

## Get the creation operation

`GetCertificateOperationAsync` reads the operation that is creating a certificate, such as after calling `CreateCertificateAsync` without waiting.

```csharp
KeyVaultCertificateOperationDetails operation = await certificates.GetCertificateOperationAsync("api-tls");
```

## Cancel the creation

`CancelCertificateOperationAsync` asks to stop creating a certificate.

```csharp
await certificates.CancelCertificateOperationAsync("api-tls");
```

## Delete the creation operation

`DeleteCertificateOperationAsync` deletes the operation of a certificate once it is no longer needed. It does nothing if there is none.

```csharp
await certificates.DeleteCertificateOperationAsync("api-tls");
```

## Merge a signed certificate

`MergeCertificateAsync` completes a certificate created with an `Unknown` issuer: send the CSR from the operation to your authority, then merge the certificate it returns.

```csharp
byte[] signedByAuthority = await File.ReadAllBytesAsync("api-tls.cer");
KeyVaultCertificateDetails merged = await certificates.MergeCertificateAsync("api-tls", new[] { signedByAuthority });
```

## Import a certificate

`ImportCertificateAsync` imports a PFX or PEM certificate with its private key.

```csharp
byte[] pfx = await File.ReadAllBytesAsync("api-tls.pfx");
KeyVaultCertificateDetails imported = await certificates.ImportCertificateAsync("api-tls", pfx, password: pfxPassword);
```

## Get a certificate

`GetCertificateAsync` reads a certificate's settings and public part, the latest version or a given one.

```csharp
KeyVaultCertificateDetails certificate = await certificates.GetCertificateAsync("api-tls");
Console.WriteLine($"{certificate.Thumbprint} expires {certificate.ExpiresOn}");
```

## Download a certificate with its private key

`DownloadCertificateAsync` downloads a certificate with its private key, when the policy allows export. It needs permission to read the secret of the certificate, such as **Key Vault Secrets User**. Dispose it when done.

```csharp
using X509Certificate2 tls = await certificates.DownloadCertificateAsync("api-tls");
```

## List certificates

`GetCertificatesAsync` lists the certificates of the vault. Include the ones still being created with `includePending`.

```csharp
await foreach (KeyVaultCertificateDetails each in certificates.GetCertificatesAsync())
    Console.WriteLine($"{each.Name} {each.ExpiresOn}");
```

## List the versions of a certificate

`GetCertificateVersionsAsync` lists the versions of a certificate.

```csharp
await foreach (KeyVaultCertificateDetails version in certificates.GetCertificateVersionsAsync("api-tls"))
    Console.WriteLine(version.Version);
```

## Get the policy

`GetCertificatePolicyAsync` reads the policy used for the next version.

```csharp
CertificatePolicy policy = await certificates.GetCertificatePolicyAsync("api-tls");
```

## Update the policy

`UpdateCertificatePolicyAsync` changes the policy, such as when to renew. It applies to the next version.

```csharp
policy.LifetimeActions.Clear();
policy.LifetimeActions.Add(new LifetimeAction(CertificatePolicyAction.AutoRenew) { DaysBeforeExpiry = 30 });
await certificates.UpdateCertificatePolicyAsync("api-tls", policy);
```

## Update certificate properties

`UpdateCertificatePropertiesAsync` turns one version on or off, or changes its tags.

```csharp
await certificates.UpdateCertificatePropertiesAsync("api-tls", certificate.Version, new KeyVaultCertificateSettings { Enabled = false });
```

## Next steps

- [Azure Key Vault overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IKeyVaultCertificateClient` in the API reference](xref:Vifaa.KeyVault.IKeyVaultCertificateClient)

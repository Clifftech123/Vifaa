# Manage certificate issuers and contacts

An issuer is a certificate authority that Key Vault orders certificates from. Contacts get emails about certificates. This article shows how to manage both.

## Prerequisites

- The `Vifaa.KeyVault` package, with `IKeyVaultCertificateClient` registered as shown in the [Azure Key Vault overview](index.md). In the examples, `certificates` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.KeyVault;        // IKeyVaultCertificateClient
using Vifaa.KeyVault.Models;
```

## Create an issuer

`CreateIssuerAsync` stores the account details of a certificate authority that Key Vault works with, such as DigiCert or GlobalSign.

```csharp
var issuer = new CertificateIssuer("digicert", "DigiCert") { AccountId = accountId, Password = apiKey };
await certificates.CreateIssuerAsync(issuer);
```

## Get an issuer

`GetIssuerAsync` reads an issuer.

```csharp
CertificateIssuer issuer = await certificates.GetIssuerAsync("digicert");
```

## List issuers

`GetIssuersAsync` lists the issuers of the vault.

```csharp
await foreach (IssuerProperties each in certificates.GetIssuersAsync())
    Console.WriteLine($"{each.Name} {each.Provider}");
```

## Update an issuer

`UpdateIssuerAsync` changes an issuer, such as its credentials.

```csharp
issuer.Password = newApiKey;
await certificates.UpdateIssuerAsync(issuer);
```

## Delete an issuer

`DeleteIssuerAsync` deletes an issuer. It does nothing if there is none.

```csharp
await certificates.DeleteIssuerAsync("digicert");
```

## Set contacts

`SetContactsAsync` replaces the people Key Vault emails about expiring certificates.

```csharp
await certificates.SetContactsAsync(new[] { new CertificateContact { Name = "Platform team", Email = "platform@contoso.com" } });
```

## Get contacts

`GetContactsAsync` reads the contacts.

```csharp
IReadOnlyList<CertificateContact> contacts = await certificates.GetContactsAsync();
```

## Delete contacts

`DeleteContactsAsync` removes every contact.

```csharp
await certificates.DeleteContactsAsync();
```

## Next steps

- [Azure Key Vault overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`IKeyVaultCertificateClient` in the API reference](xref:Vifaa.KeyVault.IKeyVaultCertificateClient)

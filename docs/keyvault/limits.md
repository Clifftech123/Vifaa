# Key Vault permissions, costs and limits

What Azure Key Vault needs from Azure, what it costs, and what `Vifaa.KeyVault` leaves to other tools.

## Permissions and costs

Give the identity of the application only the role it needs, on the vault:

| To | Role |
| --- | --- |
| Read and list secrets | **Key Vault Secrets User** |
| Also set, delete, recover, back up and restore secrets | **Key Vault Secrets Officer** |
| Encrypt, decrypt, sign, verify, wrap and unwrap | **Key Vault Crypto User** |
| Create, rotate, import, delete and back up keys | **Key Vault Crypto Officer** |
| Read certificates | **Key Vault Certificate User** |
| Create, import and manage certificates, issuers and contacts | **Key Vault Certificates Officer** |
| Purge deleted items | The **Officer** role of that kind, on a vault without purge protection |
| Release a key | **Key Vault Crypto Service Release User** |

A vault that uses access policies needs the matching permissions instead, such as secret `get` and `list`.

Key Vault is billed for each operation and throttles frequent callers, so keep a value you use often instead of reading it on every request. See [Key Vault pricing](https://azure.microsoft.com/pricing/details/key-vault/).

## Secret values

The value of a secret is read with `GetValue()`; `ToString()` and serialization leave it out, so a secret object can be logged safely. Values are not cached: each read is a request to the vault.

## Not covered

| Feature | Why |
| --- | --- |
| Creating vaults, networking and role assignments | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.KeyVault`. |
| AES-GCM and AES-CBC encryption, and AES key wrap, with Managed HSM `oct` keys | They need the initialization vector and authentication tag options; use the Azure SDK `CryptographyClient` for them. |
| Managed HSM administration: security domain, full backups and local role assignments | The separate `Azure.Security.KeyVault.Administration` package. |

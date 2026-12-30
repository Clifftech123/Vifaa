# Vifaa.Identity

Set up one Microsoft Entra ID sign-in, such as a managed identity, and every Vifaa client uses it. No keys or passwords in your settings. Part of [Vifaa](https://github.com/Clifftech123/Vifaa), the .NET toolkit for Azure.

## Install

```sh
dotnet add package Vifaa.Identity
```

Add the packages of the services you use too, such as `Vifaa.KeyVault` and `Vifaa.Blobs`.

## Register

```csharp
using Vifaa;

var vifaa = builder.Services.AddVifaa(options => options.Storage.AccountName = "contoso");

if (builder.Environment.IsDevelopment())
    vifaa.AddDeveloperSignIn();  // you, as signed in to Visual Studio or the Azure CLI
else
    vifaa.AddManagedIdentity();  // the system-assigned identity of the app in Azure

vifaa.AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"))
    .AddBlobStorage();
```

For a user-assigned identity, name it:

```csharp
vifaa.AddManagedIdentity(options => options.ClientId = builder.Configuration["IdentityClientId"]);
```

A missing client ID stops the app at startup. It never falls back to another identity.

## Use

There is nothing else to call. Use the clients as before; they sign in on their first request.

```csharp
using Vifaa.KeyVault;

public sealed class DatabaseSettings(IKeyVaultSecretClient secrets)
{
    public async Task<string> GetPasswordAsync(CancellationToken cancellationToken)
    {
        var secret = await secrets.GetSecretAsync("database-password", cancellationToken: cancellationToken);
        return secret.GetValue();
    }
}
```

## Permissions and costs

An identity can do nothing until you give it a role on the service. For example, to let it read secrets:

```sh
az role assignment create \
  --assignee-object-id <principal-id-of-the-identity> \
  --assignee-principal-type ServicePrincipal \
  --role "Key Vault Secrets User" \
  --scope <resource-id-of-the-vault>
```

[The guide](https://github.com/Clifftech123/Vifaa/blob/main/docs/identity.md#give-the-identity-access) shows how to find these values and which role each package needs.

Managed identities can be used [at no extra cost](https://learn.microsoft.com/entra/identity/managed-identities-azure-resources/overview). The services you call are billed as usual.

## Which sign-in a client uses

1. What you gave that client: an Azure SDK client, a connection string, an account key or a SAS token.
2. The sign-in from this package.
3. Without this package, `DefaultAzureCredential`, as before. Storage clients have no default and need a key, a token or this package.

A `TokenCredential` that your application registered for its own use is never picked up. `Vifaa.Files` and `Vifaa.NotificationHubs` do not use this sign-in.

## Errors

A wrong identity setting throws `ArgumentException` at startup. A failed sign-in throws `AzureServiceException`, in the `Vifaa` namespace, with the error code `AuthenticationFailed`. A sign-in that works but has no role gives the error of the service, usually with status 403.

Targets .NET 8, .NET 9, .NET 10, .NET 11 and .NET Standard 2.1. Released under the MIT license. [Report an issue](https://github.com/Clifftech123/Vifaa/issues).

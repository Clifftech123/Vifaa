# Vifaa Identity guide

`Vifaa.Identity` sets up how the Vifaa clients of an application sign in to Azure. You call one method at startup and use the clients as before.

[Setup](#setup), [AddManagedIdentity](#addmanagedidentity), [AddDeveloperSignIn](#adddevelopersignin), [Give the identity access](#give-the-identity-access), [Which sign-in a client uses](#which-sign-in-a-client-uses), [What each package needs](#what-each-package-needs), [When it does not work](#when-it-does-not-work)

## Setup

```csharp
using Vifaa;

var vifaa = builder.Services.AddVifaa(options => options.Storage.AccountName = "contoso");

if (builder.Environment.IsDevelopment())
    vifaa.AddDeveloperSignIn();
else
    vifaa.AddManagedIdentity();

vifaa.AddKeyVaultSecrets(options => options.VaultUri = new Uri("https://contoso.vault.azure.net"))
    .AddBlobStorage();
```

Set up the sign-in once for each application. A second call throws, so production can never run with a developer's account because of a forgotten line. Call it before `AddBlobStorage()`, `AddQueueStorage()`, `AddTableStorage()` and `AddDataLakeStorage()`, which check their settings at once.

**Why not `DefaultAzureCredential`?** It tries several ways to sign in, one after the other. Microsoft advises [one specific credential in production](https://learn.microsoft.com/dotnet/azure/sdk/authentication/best-practices#use-deterministic-credentials-in-production-environments), because you cannot know ahead of time which one of the chain succeeds. A managed identity set up here is the only thing that is tried, and it retries when the identity service is briefly unavailable.

## AddManagedIdentity

Signs in with the managed identity of the Azure resource that runs the application, such as an App Service app or a virtual machine. There are [two types](https://learn.microsoft.com/entra/identity/managed-identities-azure-resources/overview#managed-identity-types):

| Type | Belongs to | Register |
| --- | --- | --- |
| System-assigned | One Azure resource, and is deleted with it | `AddManagedIdentity()` |
| User-assigned | Itself. Several resources can share it | `AddManagedIdentity(options => ...)` |

Turn on the system-assigned identity of an App Service app:

```sh
az webapp identity assign --resource-group <group> --name <app>
```

Name a user-assigned identity by its client ID or its resource ID, not both:

```csharp
vifaa.AddManagedIdentity(options => options.ClientId = "11111111-1111-1111-1111-111111111111");

vifaa.AddManagedIdentity(options => options.ResourceId =
    "/subscriptions/<id>/resourceGroups/<group>/providers/Microsoft.ManagedIdentity/userAssignedIdentities/<name>");
```

```sh
az identity show --resource-group <group> --name <name> --query clientId --output tsv
```

The client ID is not the object (principal) ID. Both are GUIDs, so Vifaa cannot tell them apart. Neither ID is a secret.

If you pass options and set nothing, for example because a setting is missing, the application stops at startup. It does not fall back to the system-assigned identity, which has other permissions.

**Azure Kubernetes Service.** Pods that use Microsoft Entra Workload ID sign in in [another way](https://learn.microsoft.com/azure/aks/workload-identity-overview#azure-identity-client-libraries), which this package does not set up. Leave `AddManagedIdentity` out there: `DefaultAzureCredential`, the default of the clients, includes it. For storage, register the Azure SDK client yourself.

## AddDeveloperSignIn

Signs in as you, on your own computer. It uses the account that is signed in to one of these tools, tried in this order:

| Tool | Sign in with |
| --- | --- |
| Visual Studio | Tools > Options > Azure Service Authentication |
| Azure CLI | `az login` |
| Azure PowerShell | `Connect-AzAccount` |
| Azure Developer CLI | `azd auth login` |

Your account needs the same roles as the application. It often has more permissions than the application gets in Azure, so test there too. See [developer accounts](https://learn.microsoft.com/dotnet/azure/sdk/authentication/local-development-dev-accounts).

Visual Studio Code is not in the list, because its sign-in needs another package. Use the Azure CLI with it.

## Give the identity access

An identity can do nothing until it has a role on the service. A role assignment uses the **principal ID** of the identity. For a system-assigned identity, `az webapp identity assign` prints it as `principalId`. For a user-assigned identity:

```sh
az identity show --resource-group <group> --name <name> --query principalId --output tsv
```

```sh
az role assignment create \
  --assignee-object-id <principal-id> \
  --assignee-principal-type ServicePrincipal \
  --role "Storage Blob Data Contributor" \
  --scope <resource-id-of-the-storage-account>
```

Give the smallest role that works, on one resource instead of the whole subscription. A new role assignment [can take up to 10 minutes](https://learn.microsoft.com/azure/storage/blobs/authorize-access-azure-active-directory#role-assignment-propagation-delays-for-blob-data-access) to work. **Owner** and **Contributor** manage a storage account but do not give access to its data.

Managed identities can be used [at no extra cost](https://learn.microsoft.com/entra/identity/managed-identities-azure-resources/overview#what-are-managed-identities). The services you call are billed as usual.

## Which sign-in a client uses

The first of these that applies:

1. **What you gave that client.** An Azure SDK client, a connection string, an account key or a SAS token.
2. **The sign-in from this package.** All clients share it, so they also share its cache of tokens.
3. **The default without this package.** `DefaultAzureCredential`. Storage clients have no default and need a key or a token.

A `TokenCredential` that your application registered for its own use is never picked up, and asking the services for a `TokenCredential` does not return the one from this package.

## What each package needs

| Package | Set | Roles |
| --- | --- | --- |
| Vifaa.Blobs | `options.Storage.AccountName` in `AddVifaa` | [Guide](blobs.md#permissions-and-costs) |
| Vifaa.Queues | `options.Storage.AccountName` in `AddVifaa` | [Guide](queues.md#permissions-and-costs) |
| Vifaa.Tables | `options.Storage.AccountName` in `AddVifaa` | [Guide](tables.md#permissions-and-costs) |
| Vifaa.DataLake | `options.Storage.AccountName` in `AddVifaa` | [Guide](datalake.md#permissions-and-costs) |
| Vifaa.KeyVault | `VaultUri` | [Guide](keyvault.md#permissions-and-costs) |
| Vifaa.ServiceBus | `FullyQualifiedNamespace` | [Guide](servicebus.md#permissions-and-costs) |
| Vifaa.CosmosDB | `AccountEndpoint` | [Guide](cosmosdb.md#permissions-and-costs) |
| Vifaa.WebPubSub | `Endpoint` | [Guide](webpubsub.md#permissions-and-costs) |
| Vifaa.SignalR | `Endpoint` | [Guide](signalr.md#permissions-and-costs) |
| Vifaa.EventHubs | `FullyQualifiedNamespace`, and `CheckpointContainerUri` to read | [Guide](eventhubs.md#permissions-and-costs) |
| Vifaa.EventGrid | `Endpoint` | [Guide](eventgrid.md#permissions-and-costs) |
| Vifaa.ManagedRedis | `Endpoint` | [Guide](managedredis.md#permissions-and-costs) |

These do not use the sign-in:

- **Vifaa.Files.** Over the REST API that this package uses, an identity gets access that [ignores the permissions on files and folders](https://learn.microsoft.com/azure/storage/files/authorize-oauth-rest). That should be your decision, so register a `ShareServiceClient` yourself if you want it.
- **Vifaa.NotificationHubs.** It connects with a connection string.

With an identity, `GenerateBlobSasUri` and `GenerateContainerSasUri` throw `InvalidOperationException`. They sign links with the account key.

## When it does not work

| You see | Look at |
| --- | --- |
| `ArgumentException` at startup | The client ID or resource ID is missing or not valid. For storage: the sign-in was added after the storage client |
| `InvalidOperationException` at startup | The sign-in was set up twice |
| `AzureServiceException` with `ErrorCode` `AuthenticationFailed` | The sign-in failed. The identity is not turned on, not assigned to this resource, or has another client ID. On your computer: sign in to one of the tools again |
| `AzureServiceException` with `StatusCode` 403 | The sign-in worked, but the identity has no role, or the role is not active yet |

The cause is in `InnerException`. Vifaa never logs a token or puts one in an error message.

# Create access links (SAS)

A shared access signature (SAS) link gives time-limited access to a table or the account without sharing a key. This article shows how to create them.

## Prerequisites

- The `Vifaa.Tables` package, with `ITableStorageClient` registered as shown in the [Azure Table Storage overview](index.md). In the examples, `tables` is that client.
- These `using` directives:

```csharp
using Vifaa;
using Vifaa.Tables;        // ITableStorageClient, TableStorageFilter
using Vifaa.Tables.Models; // TableStorageEntity
using Azure.Data.Tables.Models; // TableSignedIdentifier, TableServiceProperties
using Azure.Data.Tables.Sas;        // TableAccountSasPermissions, for account links
```

## Create a table link

`GenerateTableSasUri` creates a link to one table that works for the given time, signed with the account key. It reads by default. Pass a `partitionKey` to limit the link to one partition.

```csharp
Uri link = tables.GenerateTableSasUri("customers", TimeSpan.FromHours(1), TableAccessPermissions.Read, partitionKey: "ghana");
```

## Create an account link

`GenerateAccountSasUri` creates an address of the service with an account shared access signature, which reaches every table in the account. Prefer a link for one item, which grants less. It needs a client that signs in with the account key.

```csharp
Uri link = tables.GenerateAccountSasUri(TimeSpan.FromHours(1),
    TableAccountSasPermissions.Read | TableAccountSasPermissions.List, TableAccountSasResourceTypes.Container | TableAccountSasResourceTypes.Object);
```

## Next steps

- [Azure Table Storage overview](index.md)
- [Permissions, costs and limits](limits.md)
- [`ITableStorageClient` in the API reference](xref:Vifaa.Tables.ITableStorageClient)

# Cosmos DB permissions, costs and limits

What Azure Cosmos DB needs from Azure, what it costs, and what `Vifaa.CosmosDB` leaves to other tools.

## Permissions and costs

With managed identity, the application needs a Cosmos DB **data plane** role, such as **Cosmos DB Built-in Data Reader** to read, or **Cosmos DB Built-in Data Contributor** to write. Azure portal roles such as Reader do not give access to items. Assign it with `az cosmosdb sql role assignment create`.

Every read and query costs request units. A query without a partition key searches every partition and costs more. See [Cosmos DB pricing](https://azure.microsoft.com/pricing/details/cosmos-db/).

## Not covered

| Feature | Why |
| --- | --- |
| Creating accounts, regions, backups and role assignments | Azure Resource Manager tasks. Use Bicep, Terraform or `Azure.ResourceManager.CosmosDB`. |
| Stored procedures, triggers and user-defined functions | Microsoft advises keeping that logic in the application; use `Container.Scripts` on your own `CosmosClient` if needed. |
| The change feed in all-versions-and-deletes mode | Still in preview in the SDK. |
| Client encryption keys (Always Encrypted) | Needs the separate `Microsoft.Azure.Cosmos.Encryption` package and its own client setup. |

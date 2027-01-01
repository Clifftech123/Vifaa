# Table Storage permissions, costs and limits

What Azure Table Storage needs from Azure, what it costs, and what `Vifaa.Tables` leaves to other tools.

## Permissions and costs

With an identity, give the application **Storage Table Data Contributor**, or **Storage Table Data Reader** to read. Access policies and service properties need a management role such as **Storage Account Contributor**, or the account key. Azure Cosmos DB for Table uses its own roles.

Table Storage bills for the data stored and for each operation; a query page is one operation. See [Table Storage pricing](https://azure.microsoft.com/pricing/details/storage/tables/).

## Names

Table names are 3 to 63 letters and numbers, starting with a letter. Other names throw `ArgumentException` before any request is sent.

## Not covered

| Feature | Why |
| --- | --- |
| Creating storage accounts and Cosmos DB for Table accounts | Azure Resource Manager tasks. Use Bicep, Terraform or the `Azure.ResourceManager` packages. |
| Table SAS links | Create them on a `TableServiceClient` you configure, with its account key. |

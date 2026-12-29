using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using Azlume.Core;
using Azlume.Core.Domain.Abstractions;
using Azlume.Core.Domain.Models;
using AzureTableEntity = Azure.Data.Tables.TableEntity;
using CustomITableEntity = Azlume.Core.Domain.Models.ITableEntity;

namespace Azlume.Tables;

/// <summary>
/// Azure Table Storage client implementation that wraps the Azure.Data.Tables SDK.
/// Provides simplified access to Azure Table Storage operations including table management and entity CRUD operations.
/// <para>
/// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/tables/table-storage-overview">Azure Table Storage Overview</see>
/// </para>
/// <para>
/// SDK Reference: <see href="https://learn.microsoft.com/en-us/dotnet/api/azure.data.tables">Azure.Data.Tables Namespace</see>
/// </para>
/// </summary>

public partial class TableClient : ITableClient {
    private readonly TableServiceClient _tableServiceClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="TableClient"/> class.
    /// <para>
    /// Supports multiple authentication methods:
    /// - Connection string (recommended for development)
    /// - Trusted HTTPS service URI with account credentials
    /// - Account name and key (for explicit credential scenarios)
    /// </para>
    /// <para>
    /// Learn more: <see href="https://learn.microsoft.com/en-us/azure/storage/tables/table-storage-how-to-use-dotnet">Use Azure Table Storage with .NET</see>
    /// </para>
    /// </summary>
    /// <param name="options">Configuration options for connecting to Azure Table Storage.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when required options are invalid or missing.</exception>
    public TableClient(StorageOptions options) {
        _tableServiceClient = StorageClientConfiguration.Create(options, "table", new TableClientOptions(),
            static (connection, sdk) => new TableServiceClient(connection, sdk),
            static (uri, sas, sdk) => new TableServiceClient(uri, sas, sdk),
            static (uri, account, key, sdk) => new TableServiceClient(uri, new TableSharedKeyCredential(account, key), sdk));
    }

    /// <summary>Use an SDK client configured by the application, including managed identity.</summary>
    public static TableClient FromClient(TableServiceClient client) => new TableClient(client);

    private TableClient(TableServiceClient client) {
        _tableServiceClient = client ?? throw new ArgumentNullException(nameof(client));

    }

    /// <summary>
    /// Disposes the TableClient instance.
    /// <para>
    /// Note: TableServiceClient does not implement IDisposable, so this method has no implementation.
    /// It exists to satisfy the ITableClient interface contract.
    /// </para>
    /// </summary>
    public void Dispose() {
        // TableServiceClient doesn't implement IDisposable, so nothing to dispose
    }
}

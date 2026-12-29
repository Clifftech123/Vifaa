using System;
using Azure.Data.Tables;
using Azlume.Core.Domain.Abstractions;

namespace Azlume;

/// <summary>Register Azure Tables with the application service collection.</summary>
public static class TablesRegistration {
    /// <summary>Reuse a registered SDK client or supply a singleton factory.</summary>
    public static AzlumeBuilder AddTables(this AzlumeBuilder builder, Func<IServiceProvider, TableServiceClient> factory = null) =>
        builder.AddClient<TableServiceClient, ITableClient>(factory, Azlume.Tables.TableClient.FromClient);
}

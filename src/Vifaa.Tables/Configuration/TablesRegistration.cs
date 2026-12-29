using System;
using Azure.Data.Tables;

namespace Vifaa;

/// <summary>Register Azure Tables with the application service collection.</summary>
public static class TablesRegistration {
    /// <summary>Connect with the options passed to AddVifaa, a registered SDK client, or the supplied factory. An SDK client wins over the options.</summary>
    public static VifaaBuilder AddTables(this VifaaBuilder builder, Func<IServiceProvider, TableServiceClient> factory = null) =>
        builder.AddStorageClient<TableServiceClient, Vifaa.Tables.ITableClient>(factory,
            Vifaa.Tables.TableClient.FromClient, options => new Vifaa.Tables.TableClient(options.Storage, options.Retry));
}

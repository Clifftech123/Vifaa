namespace Vifaa.CosmosDB;

/// <summary>The Azure Cosmos DB account that <see cref="ICosmosManagementClient"/> manages.</summary>
public class CosmosManagementOptions {
    /// <summary>A connection string with the account key. Leave it empty to sign in with an identity instead.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>The HTTPS address of the account, such as <c>https://contoso.documents.azure.com:443/</c>, to sign in to with an identity.</summary>
    public Uri? AccountEndpoint { get; set; }

    /// <summary>Checks that exactly one way to connect is set.</summary>
    /// <exception cref="ArgumentException">Both or neither of the settings are set, or the address is not HTTPS.</exception>
    public void Validate() {
        if (string.IsNullOrWhiteSpace(ConnectionString) == (AccountEndpoint == null))
            throw new ArgumentException("Set either ConnectionString or AccountEndpoint.");
        if (AccountEndpoint != null && (!AccountEndpoint.IsAbsoluteUri || AccountEndpoint.Scheme != Uri.UriSchemeHttps))
            throw new ArgumentException("Set AccountEndpoint to the HTTPS address of the account.");
    }
}

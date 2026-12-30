namespace Vifaa.CosmosDB;

/// <summary>How to reach a Cosmos DB database. Set the database and one way to connect.</summary>
/// <remarks>A connection string is a secret. Keep it out of source control.</remarks>
public class CosmosItemOptions {
    /// <summary>The name of the database.</summary>
    public string? DatabaseName { get; set; }

    /// <summary>The connection string of the account.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// The address of the account, such as <c>https://contoso.documents.azure.com</c>. The application signs in
    /// with <c>DefaultAzureCredential</c>, which uses managed identity in Azure, unless
    /// <c>Vifaa.Identity</c> sets up another credential.
    /// </summary>
    public Uri? AccountEndpoint { get; set; }

    /// <summary>The <see cref="Validate"/> operation checks that the settings are complete.</summary>
    /// <exception cref="ArgumentException">A setting is missing or not valid, or two ways to connect are set.</exception>
    public void Validate() {
        Guard.NotBlank(DatabaseName!, nameof(DatabaseName));
        if (string.IsNullOrWhiteSpace(ConnectionString) == (AccountEndpoint == null))
            throw new ArgumentException("Set either ConnectionString or AccountEndpoint.");
        if (AccountEndpoint != null && (!AccountEndpoint.IsAbsoluteUri || AccountEndpoint.Scheme != Uri.UriSchemeHttps))
            throw new ArgumentException("Set AccountEndpoint to the HTTPS address of the account.");
    }
}

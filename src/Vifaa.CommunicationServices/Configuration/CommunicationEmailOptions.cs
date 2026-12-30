namespace Vifaa.CommunicationServices;

/// <summary>How to reach the Communication Services resource that sends email. Set one of the two values.</summary>
/// <remarks>A connection string holds an access key, which is a secret. Keep it out of source control.</remarks>
public class CommunicationEmailOptions {
    /// <summary>The connection string of the resource.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// The address of the resource, such as <c>https://contoso.communication.azure.com</c>. The application signs
    /// in with <c>DefaultAzureCredential</c>, which uses managed identity in Azure.
    /// </summary>
    public Uri? Endpoint { get; set; }

    /// <summary>
    /// The <see cref="Validate"/> operation checks that exactly one way to connect is set and that it is well formed.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Neither value is set, both are, the address is not a plain HTTPS address, or the connection string does not
    /// hold such an address and an access key.
    /// </exception>
    public void Validate() => CommunicationConnection.Require(ConnectionString, Endpoint);
}

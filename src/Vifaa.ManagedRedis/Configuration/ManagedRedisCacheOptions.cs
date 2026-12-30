namespace Vifaa.ManagedRedis;

/// <summary>How to reach an Azure Managed Redis instance. Set one of the two values.</summary>
/// <remarks>
/// The connection always uses TLS, and an instance that is set to non-TLS access only cannot be used. A
/// connection string holds the access key, which is a secret. Keep it out of source control.
/// </remarks>
public class ManagedRedisCacheOptions {
    /// <summary>
    /// The endpoint of the instance, such as <c>contoso.eastus.redis.azure.net</c>. Port 10000 is used when none
    /// is given. The application signs in to Microsoft Entra ID with <c>DefaultAzureCredential</c>, which uses
    /// managed identity in Azure, unless <c>Vifaa.Identity</c> sets up another credential. The sign-in is renewed
    /// before it expires.
    /// </summary>
    public string? Endpoint { get; set; }

    /// <summary>
    /// A connection string with the endpoint and an access key, such as
    /// <c>contoso.eastus.redis.azure.net:10000,password=...</c>. Access keys must be enabled on the instance.
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// The <see cref="Validate"/> operation checks that exactly one way to connect is set, and that it is valid. It
    /// does not connect.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Neither value is set, both are, or the value is not valid. The message never contains the connection string.
    /// </exception>
    public void Validate() => ManagedRedisConfigurationFactory.Create(this, VifaaRetryOptions.Default);
}

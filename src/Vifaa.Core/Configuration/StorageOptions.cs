using System.Text.RegularExpressions;

namespace Vifaa;

/// <summary>
/// How to reach a storage account. Give a connection string, or an account name with either an account key
/// or a SAS token. An account name on its own works for Blobs, Queues, Tables and Data Lake when
/// <c>Vifaa.Identity</c> sets up the credential.
/// </summary>
/// <remarks>
/// Keys, tokens and connection strings are secrets. Keep them out of source control.
/// </remarks>
public class StorageOptions {
    /// <summary>The name of the storage account.</summary>
    public string? AccountName { get; set; }

    /// <summary>The account key. Set this or <see cref="SasToken"/>, not both.</summary>
    public string? AccountKey { get; set; }

    /// <summary>The connection string. When it is set, the other settings are not used.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// Optional. The HTTPS address of one service, such as a private endpoint. The public address of the
    /// account is used when this is not set.
    /// </summary>
    public Uri? ServiceUri { get; set; }

    /// <summary>A shared access signature (SAS) token. Set this or <see cref="AccountKey"/>, not both.</summary>
    public string? SasToken { get; set; }

    /// <summary>
    /// The <see cref="Validate"/> operation checks that the settings are complete and safe to use. A connection
    /// string is not checked here; the Azure SDK checks it when the client is created.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// A setting is missing or invalid, both a key and a token are set, or the address is not a plain HTTPS address.
    /// </exception>
    public void Validate() {
        if (!string.IsNullOrWhiteSpace(ConnectionString)) {
            return; // Connection string authentication is sufficient
        }

        Guard.NotBlank(AccountName, nameof(AccountName));
        if (ServiceUri != null && (!ServiceUri.IsAbsoluteUri || ServiceUri.Scheme != Uri.UriSchemeHttps ||
            ServiceUri.UserInfo.Length != 0 || ServiceUri.Query.Length != 0 || ServiceUri.Fragment.Length != 0))
            throw new ArgumentException("Use a trusted HTTPS service endpoint without embedded credentials.", nameof(ServiceUri));

        if (ServiceUri == null && !Regex.IsMatch(AccountName!, @"^[a-z0-9]{3,24}\z"))
            throw new ArgumentException("Invalid storage account name.", nameof(AccountName));
        if (string.IsNullOrWhiteSpace(AccountKey) == string.IsNullOrWhiteSpace(SasToken))
            throw new ArgumentException("Choose either a shared key or a SAS token.");
    }

    /// <summary>
    /// Creates settings that connect with a connection string.
    /// </summary>
    /// <param name="connectionString">
    /// The connection string of the storage account.
    /// </param>
    /// <returns>
    /// A new <see cref="StorageOptions"/> with those values.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// A value is <c>null</c>, empty or white space.
    /// </exception>
    public static StorageOptions CreateFromConnectionString(string connectionString) {
        Guard.NotBlank(connectionString, nameof(connectionString));

        return new StorageOptions {
            ConnectionString = connectionString
        };
    }

    /// <summary>
    /// Creates settings that connect with the account key.
    /// </summary>
    /// <param name="accountName">
    /// The name of the storage account.
    /// </param>
    /// <param name="accountKey">
    /// The account key.
    /// </param>
    /// <returns>
    /// A new <see cref="StorageOptions"/> with those values.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// A value is <c>null</c>, empty or white space.
    /// </exception>
    public static StorageOptions CreateFromAccountKey(string accountName, string accountKey) {
        Guard.NotBlank(accountName, nameof(accountName));
        Guard.NotBlank(accountKey, nameof(accountKey));

        return new StorageOptions {
            AccountName = accountName,
            AccountKey = accountKey
        };
    }

    /// <summary>
    /// Creates settings that connect with a SAS token.
    /// </summary>
    /// <param name="accountName">
    /// The name of the storage account.
    /// </param>
    /// <param name="sasToken">
    /// The SAS token, with or without the leading question mark.
    /// </param>
    /// <returns>
    /// A new <see cref="StorageOptions"/> with those values.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// A value is <c>null</c>, empty or white space.
    /// </exception>
    public static StorageOptions CreateFromSasToken(string accountName, string sasToken) {
        Guard.NotBlank(accountName, nameof(accountName));
        Guard.NotBlank(sasToken, nameof(sasToken));

        return new StorageOptions {
            AccountName = accountName,
            SasToken = sasToken
        };
    }
}

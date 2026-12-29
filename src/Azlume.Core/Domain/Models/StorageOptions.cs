using System;

namespace Azlume.Core.Domain.Models {
    /// <summary>
    /// Configuration options for Azure Storage services.
    /// Supports three authentication methods:
    /// 1. Connection String (takes precedence)
    /// 2. Account Name + Account Key
    /// 3. Account Name + SAS Token
    /// </summary>
    public class StorageOptions {
        #region Properties

        /// <summary>
        /// Azure Storage account name
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// Azure Storage account key for shared key authentication
        /// </summary>
        public string AccountKey { get; set; }

        /// <summary>
        /// Connection string for Azure Storage (takes precedence over other authentication methods)
        /// </summary>
        public string ConnectionString { get; set; }

        /// <summary>
        /// Custom service URI for Azure Storage (optional)
        /// </summary>
        public Uri ServiceUri { get; set; }

        /// <summary>
        /// SAS (Shared Access Signature) token for authentication
        /// </summary>
        public string SasToken { get; set; }

        /// <summary>
        /// Retry policy options for automatic handling of transient failures.
        /// If not specified, default retry policy will be used (3 retries with exponential backoff).
        /// Set to RetryOptions.None to disable automatic retries.
        /// </summary>
        public RetryOptions RetryOptions { get; set; } = RetryOptions.Default;

        #endregion

        #region Public Methods

        /// <summary>
        /// Validates that the storage options are correctly configured with proper authentication
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when configuration is invalid</exception>
        public void Validate() {
            if (!string.IsNullOrWhiteSpace(ConnectionString)) {
                return; // Connection string authentication is sufficient
            }

            Require(AccountName, nameof(AccountName));
            if (ServiceUri != null && (!ServiceUri.IsAbsoluteUri || ServiceUri.Scheme != Uri.UriSchemeHttps ||
                ServiceUri.UserInfo.Length != 0 || ServiceUri.Query.Length != 0 || ServiceUri.Fragment.Length != 0))
                throw new ArgumentException("Use a trusted HTTPS service endpoint without embedded credentials.", nameof(ServiceUri));

            if (ServiceUri == null && !System.Text.RegularExpressions.Regex.IsMatch(AccountName, @"^[a-z0-9]{3,24}\z"))
                throw new ArgumentException("Invalid storage account name.", nameof(AccountName));
            if (string.IsNullOrWhiteSpace(AccountKey) == string.IsNullOrWhiteSpace(SasToken))
                throw new ArgumentException("Choose either a shared key or a SAS token.");
        }

        #endregion

        #region Factory Methods

        /// <summary>
        /// Creates a storage options instance from a connection string
        /// </summary>
        /// <param name="connectionString">The connection string for Azure Storage</param>
        /// <returns>A StorageOptions instance configured with the provided connection string</returns>
        /// <exception cref="ArgumentException">Thrown when connectionString is null or empty</exception>
        public static StorageOptions CreateFromConnectionString(string connectionString) {
            Require(connectionString, nameof(connectionString));

            return new StorageOptions {
                ConnectionString = connectionString
            };
        }

        /// <summary>
        /// Creates a storage options instance from account name and key
        /// </summary>
        /// <param name="accountName">The Azure Storage account name</param>
        /// <param name="accountKey">The Azure Storage account key</param>
        /// <returns>A StorageOptions instance configured with the provided account name and key</returns>
        /// <exception cref="ArgumentException">Thrown when accountName or accountKey is null or empty</exception>
        public static StorageOptions CreateFromAccountKey(string accountName, string accountKey) {
            Require(accountName, nameof(accountName));
            Require(accountKey, nameof(accountKey));

            return new StorageOptions {
                AccountName = accountName,
                AccountKey = accountKey
            };
        }

        /// <summary>
        /// Creates a storage options instance from account name and SAS token
        /// </summary>
        /// <param name="accountName">The Azure Storage account name</param>
        /// <param name="sasToken">The SAS (Shared Access Signature) token</param>
        /// <returns>A StorageOptions instance configured with the provided account name and SAS token</returns>
        /// <exception cref="ArgumentException">Thrown when accountName or sasToken is null or empty</exception>
        public static StorageOptions CreateFromSasToken(string accountName, string sasToken) {
            Require(accountName, nameof(accountName));
            Require(sasToken, nameof(sasToken));

            return new StorageOptions {
                AccountName = accountName,
                SasToken = sasToken
            };
        }

        #endregion

        private static void Require(string value, string name) {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("A non-empty value is required.", name);
        }
    }
}

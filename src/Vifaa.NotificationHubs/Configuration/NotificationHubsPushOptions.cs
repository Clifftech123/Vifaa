using System.Text.RegularExpressions;

namespace Vifaa.NotificationHubs;

/// <summary>How to reach a notification hub. Set both values.</summary>
/// <remarks>A connection string is a secret. Keep it out of source control.</remarks>
public class NotificationHubsPushOptions {
    /// <summary>
    /// The connection string of an access policy of the hub that has the <c>Send</c> right:
    /// <c>Endpoint=sb://...;SharedAccessKeyName=...;SharedAccessKey=...</c>.
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>The name of the hub.</summary>
    public string? HubName { get; set; }

    /// <summary>The <see cref="Validate"/> operation checks the connection string and the hub name.</summary>
    /// <exception cref="ArgumentException">A value is missing or not valid.</exception>
    public void Validate() {
        // The messages never quote a value: the connection string holds the key.
        if (!IsConnectionString(ConnectionString))
            throw new ArgumentException(
                "Set ConnectionString to Endpoint=sb://...;SharedAccessKeyName=...;SharedAccessKey=... and nothing else.");
        // The name becomes part of the request address.
        if (HubName == null || !Regex.IsMatch(HubName, @"\A[A-Za-z0-9][A-Za-z0-9._-]{0,259}\z"))
            throw new ArgumentException(
                "Set HubName to the name of the hub: up to 260 letters, numbers, periods, hyphens and underscores, starting with a letter or number.");
    }

    // The Azure SDK reads only these three keys, and appends anything else to the value before it.
    private static bool IsConnectionString(string? connectionString) {
        if (string.IsNullOrWhiteSpace(connectionString)) return false;
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var parts = connectionString!.Split(';');
        for (var index = 0; index < parts.Length; index++) {
            if (parts[index].Length == 0 && index == parts.Length - 1) break;
            var equals = parts[index].IndexOf('=');
            if (equals <= 0) return false;
            var key = parts[index].Substring(0, equals);
            var value = parts[index].Substring(equals + 1);
            if (string.IsNullOrWhiteSpace(value) || values.ContainsKey(key)) return false;
            values.Add(key, value);
        }

        return values.Count == 3 &&
               values.TryGetValue("Endpoint", out var endpoint) &&
               Uri.TryCreate(endpoint, UriKind.Absolute, out var address) &&
               (address.Scheme == "sb" || address.Scheme == Uri.UriSchemeHttps) && address.Host.Length != 0 &&
               values.TryGetValue("SharedAccessKeyName", out var keyName) && keyName.Length <= 256 &&
               values.TryGetValue("SharedAccessKey", out var key256) && key256.Length <= 256;
    }
}

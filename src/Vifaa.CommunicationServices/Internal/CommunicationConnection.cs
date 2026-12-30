namespace Vifaa.CommunicationServices.Internal;

/// <summary>Checks connection settings at registration. Error messages never repeat the values.</summary>
internal static class CommunicationConnection {
    internal static void Require(string? connectionString, Uri? endpoint) {
        if (string.IsNullOrWhiteSpace(connectionString) == (endpoint == null))
            throw new ArgumentException("Set either ConnectionString or Endpoint.");
        if (endpoint != null) {
            if (!IsResourceAddress(endpoint))
                throw new ArgumentException("Set Endpoint to the HTTPS address of the Communication Services resource.");
            return;
        }

        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in connectionString!.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)) {
            var separator = part.IndexOf('=');
            if (part.Trim().Length == 0) continue;
            var name = separator > 0 ? part.Substring(0, separator).Trim() : string.Empty;
            // The SDK refuses these later, with a message that can quote part of the key.
            if (name.Length == 0 || values.ContainsKey(name))
                throw new ArgumentException("The connection string has a part that is not name=value, or a name twice.");
            values[name] = part.Substring(separator + 1).Trim();
        }

        if (!values.TryGetValue("endpoint", out var address) || !Uri.TryCreate(address, UriKind.Absolute, out var uri) ||
            !IsResourceAddress(uri) || !values.TryGetValue("accesskey", out var key) || !IsBase64(key))
            throw new ArgumentException(
                "The connection string needs an HTTPS endpoint and an access key: endpoint=https://...;accesskey=...");
    }

    private static bool IsResourceAddress(Uri uri) => uri.IsAbsoluteUri && uri.Scheme == Uri.UriSchemeHttps &&
        uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0 && uri.AbsolutePath == "/";

    // The SDK decodes the key only when it sends, so a mistyped key would otherwise fail on the first message.
    private static bool IsBase64(string key) {
        if (key.Length == 0) return false;
        try {
            Convert.FromBase64String(key);
            return true;
        }
        catch (FormatException) {
            return false;
        }
    }
}

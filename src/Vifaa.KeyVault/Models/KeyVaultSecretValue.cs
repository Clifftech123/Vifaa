namespace Vifaa.KeyVault.Models;

/// <summary>A secret and its value.</summary>
/// <remarks>
/// The value is a method, not a property, so that serializers and loggers which read properties do not capture it.
/// </remarks>
public class KeyVaultSecretValue : KeyVaultSecretVersion {
    private readonly string _value;

    /// <summary>Creates a secret, for example in a test of code that reads secrets.</summary>
    /// <param name="value">The value of the secret.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public KeyVaultSecretValue(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Returns the value of the secret. Do not log it.</summary>
    /// <returns>The value.</returns>
    public string GetValue() => _value;

    /// <summary>Returns the name and version, never the value.</summary>
    /// <returns>A description that is safe to log.</returns>
    public override string ToString() => $"Secret '{Name}' version '{Version}' (value hidden)";
}

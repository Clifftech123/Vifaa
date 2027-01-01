namespace Vifaa.KeyVault.Models;

/// <summary>The state of a certificate being created or renewed.</summary>
public class KeyVaultCertificateOperationDetails {
    /// <summary>The name of the certificate.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The state, such as <c>inProgress</c>, <c>completed</c>, <c>cancelled</c> or <c>failed</c>.</summary>
    public string? Status { get; set; }

    /// <summary>More about the state, as the issuer reports it.</summary>
    public string? StatusDetails { get; set; }

    /// <summary>Whether the operation has finished, one way or another.</summary>
    public bool IsCompleted { get; set; }

    /// <summary>Whether someone asked to cancel it.</summary>
    public bool CancellationRequested { get; set; }

    /// <summary>The issuer, such as <c>Self</c>, <c>Unknown</c> or a configured one.</summary>
    public string? IssuerName { get; set; }

    /// <summary>The certificate signing request, for an <c>Unknown</c> issuer to sign. Merge the result with <c>MergeCertificateAsync</c>.</summary>
    public byte[]? Csr { get; set; }

    /// <summary>The error code, when it failed.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>The error message, when it failed.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>The certificate, once it is ready and the call waited for it; otherwise <c>null</c>.</summary>
    public KeyVaultCertificateDetails? Certificate { get; set; }
}

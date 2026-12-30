namespace Vifaa.CommunicationServices.Models;

/// <summary>An email address, with an optional name to show.</summary>
public class CommunicationEmailAddress {
    /// <summary>Creates an address.</summary>
    /// <param name="address">The email address.</param>
    /// <param name="displayName">Optional. The name to show.</param>
    /// <exception cref="ArgumentNullException"><paramref name="address"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="address"/> is empty.</exception>
    public CommunicationEmailAddress(string address, string? displayName = null) {
        Guard.NotBlank(address, nameof(address));
        Address = address;
        DisplayName = displayName;
    }

    /// <summary>The email address.</summary>
    public string Address { get; }

    /// <summary>The name to show, if one was given.</summary>
    public string? DisplayName { get; }
}

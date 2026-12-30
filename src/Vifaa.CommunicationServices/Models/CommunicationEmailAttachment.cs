namespace Vifaa.CommunicationServices.Models;

/// <summary>A file sent with an email.</summary>
public class CommunicationEmailAttachment {
    /// <summary>Creates an attachment.</summary>
    /// <param name="name">The file name the recipient sees.</param>
    /// <param name="contentType">The type of the content, such as <c>application/pdf</c>.</param>
    /// <param name="content">The bytes of the file.</param>
    /// <exception cref="ArgumentNullException">A value is null.</exception>
    /// <exception cref="ArgumentException">The name or the type is empty.</exception>
    public CommunicationEmailAttachment(string name, string contentType, BinaryData content) {
        Guard.NotBlank(name, nameof(name));
        Guard.NotBlank(contentType, nameof(contentType));
        Name = name;
        ContentType = contentType;
        Content = content ?? throw new ArgumentNullException(nameof(content));
    }

    /// <summary>The file name the recipient sees.</summary>
    public string Name { get; }

    /// <summary>The type of the content.</summary>
    public string ContentType { get; }

    /// <summary>The bytes of the file.</summary>
    public BinaryData Content { get; }

    /// <summary>Optional. Set it to show the file inside the HTML body, referred to as <c>cid:</c> followed by this value.</summary>
    public string? ContentId { get; set; }
}

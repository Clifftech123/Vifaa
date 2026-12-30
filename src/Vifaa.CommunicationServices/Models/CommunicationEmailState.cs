namespace Vifaa.CommunicationServices.Models;

/// <summary>How far an email send operation has got. None of these values says that an email was delivered.</summary>
public enum CommunicationEmailState {
    /// <summary>The service sent a state that this version does not know.</summary>
    Unknown,

    /// <summary>The service has not started to process the email.</summary>
    NotStarted,

    /// <summary>The service is processing the email.</summary>
    Running,

    /// <summary>
    /// The send operation succeeded: the email is out for delivery. It can still bounce, be filtered or be
    /// suppressed. The Azure SDK calls this <c>Succeeded</c>.
    /// </summary>
    OutForDelivery,

    /// <summary>The send operation failed, and the email was not sent.</summary>
    Failed,

    /// <summary>The send operation was cancelled by the service.</summary>
    Canceled
}

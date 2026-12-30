namespace Vifaa.CommunicationServices.Models;

/// <summary>The state of one email send operation.</summary>
public class CommunicationEmailStatus {
    /// <summary>Creates a status, for example in a test of code that sends email.</summary>
    /// <param name="operationId">The identifier of the send operation.</param>
    /// <param name="state">How far the operation has got.</param>
    /// <param name="errorCode">Optional. Why the operation failed.</param>
    public CommunicationEmailStatus(Guid operationId, CommunicationEmailState state, string? errorCode = null) {
        OperationId = operationId;
        State = state;
        ErrorCode = errorCode;
    }

    /// <summary>The identifier of the send operation.</summary>
    public Guid OperationId { get; }

    /// <summary>How far the operation has got.</summary>
    public CommunicationEmailState State { get; }

    /// <summary>The error code of the service when the operation failed, when it sent one.</summary>
    public string? ErrorCode { get; }

    /// <summary>Whether the state can no longer change.</summary>
    public bool IsFinished => State is CommunicationEmailState.OutForDelivery or CommunicationEmailState.Failed
        or CommunicationEmailState.Canceled;
}

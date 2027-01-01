namespace Vifaa.ServiceBus.Internal;

/// <summary>Settles a message on the connection that received it: a receiver, or a processor's handler.</summary>
internal interface IMessageSettler {
    Task CompleteAsync(ServiceBusReceivedMessage message, CancellationToken cancellationToken);

    Task AbandonAsync(ServiceBusReceivedMessage message, IDictionary<string, object>? propertiesToModify, CancellationToken cancellationToken);

    Task DeadLetterAsync(ServiceBusReceivedMessage message, string? reason, string? description, CancellationToken cancellationToken);

    Task DeferAsync(ServiceBusReceivedMessage message, IDictionary<string, object>? propertiesToModify, CancellationToken cancellationToken);

    Task RenewLockAsync(ServiceBusReceivedMessage message, CancellationToken cancellationToken);
}

/// <summary>Settles messages received with a <see cref="ServiceBusReceiver"/>, including a session receiver.</summary>
internal sealed class ReceiverSettler(ServiceBusReceiver receiver) : IMessageSettler {
    internal ServiceBusReceiver Receiver => receiver;

    public Task CompleteAsync(ServiceBusReceivedMessage message, CancellationToken cancellationToken) =>
        receiver.CompleteMessageAsync(message, cancellationToken);

    public Task AbandonAsync(ServiceBusReceivedMessage message, IDictionary<string, object>? propertiesToModify, CancellationToken cancellationToken) =>
        receiver.AbandonMessageAsync(message, propertiesToModify, cancellationToken);

    public Task DeadLetterAsync(ServiceBusReceivedMessage message, string? reason, string? description, CancellationToken cancellationToken) =>
        receiver.DeadLetterMessageAsync(message, reason, description, cancellationToken);

    public Task DeferAsync(ServiceBusReceivedMessage message, IDictionary<string, object>? propertiesToModify, CancellationToken cancellationToken) =>
        receiver.DeferMessageAsync(message, propertiesToModify, cancellationToken);

    public Task RenewLockAsync(ServiceBusReceivedMessage message, CancellationToken cancellationToken) =>
        receiver is ServiceBusSessionReceiver
            ? throw new InvalidOperationException("Messages of a session are locked with the session. Renew the session lock instead.")
            : receiver.RenewMessageLockAsync(message, cancellationToken);
}

/// <summary>Settles a message inside a processor's handler.</summary>
internal sealed class ProcessorSettler(ProcessMessageEventArgs args) : IMessageSettler {
    public Task CompleteAsync(ServiceBusReceivedMessage message, CancellationToken cancellationToken) =>
        args.CompleteMessageAsync(message, cancellationToken);

    public Task AbandonAsync(ServiceBusReceivedMessage message, IDictionary<string, object>? propertiesToModify, CancellationToken cancellationToken) =>
        args.AbandonMessageAsync(message, propertiesToModify, cancellationToken);

    public Task DeadLetterAsync(ServiceBusReceivedMessage message, string? reason, string? description, CancellationToken cancellationToken) =>
        args.DeadLetterMessageAsync(message, reason, description, cancellationToken);

    public Task DeferAsync(ServiceBusReceivedMessage message, IDictionary<string, object>? propertiesToModify, CancellationToken cancellationToken) =>
        args.DeferMessageAsync(message, propertiesToModify, cancellationToken);

    public Task RenewLockAsync(ServiceBusReceivedMessage message, CancellationToken cancellationToken) =>
        args.RenewMessageLockAsync(message, cancellationToken);
}

/// <summary>Settles a message inside a session processor's handler.</summary>
internal sealed class SessionProcessorSettler(ProcessSessionMessageEventArgs args) : IMessageSettler {
    public Task CompleteAsync(ServiceBusReceivedMessage message, CancellationToken cancellationToken) =>
        args.CompleteMessageAsync(message, cancellationToken);

    public Task AbandonAsync(ServiceBusReceivedMessage message, IDictionary<string, object>? propertiesToModify, CancellationToken cancellationToken) =>
        args.AbandonMessageAsync(message, propertiesToModify, cancellationToken);

    public Task DeadLetterAsync(ServiceBusReceivedMessage message, string? reason, string? description, CancellationToken cancellationToken) =>
        args.DeadLetterMessageAsync(message, reason, description, cancellationToken);

    public Task DeferAsync(ServiceBusReceivedMessage message, IDictionary<string, object>? propertiesToModify, CancellationToken cancellationToken) =>
        args.DeferMessageAsync(message, propertiesToModify, cancellationToken);

    public Task RenewLockAsync(ServiceBusReceivedMessage message, CancellationToken cancellationToken) =>
        args.RenewSessionLockAsync(cancellationToken);
}

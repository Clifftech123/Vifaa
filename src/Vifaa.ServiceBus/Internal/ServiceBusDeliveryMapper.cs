namespace Vifaa.ServiceBus.Internal;

/// <summary>Turns a received SDK message into a <see cref="ServiceBusDelivery"/>.</summary>
internal static class ServiceBusDeliveryMapper {
    internal static ServiceBusDelivery ToServiceBusDelivery(ServiceBusReceivedMessage message, ServiceBusReceiver receiver) =>
        new(message, new ReceiverSettler(receiver));
}

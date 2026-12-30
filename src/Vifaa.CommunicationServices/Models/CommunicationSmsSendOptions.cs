namespace Vifaa.CommunicationServices.Models;

/// <summary>Optional settings for sending an SMS message.</summary>
public class CommunicationSmsSendOptions {
    /// <summary>
    /// Asks the service to raise a delivery report in Azure Event Grid. You receive it only if an Event Grid
    /// subscription for it exists. The default is false.
    /// </summary>
    public bool EnableDeliveryReport { get; set; }

    /// <summary>Optional. Your own label, which the delivery report carries back. Do not put personal data in it.</summary>
    public string? Tag { get; set; }
}

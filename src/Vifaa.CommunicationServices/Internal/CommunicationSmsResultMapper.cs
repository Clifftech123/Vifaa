namespace Vifaa.CommunicationServices.Internal;

/// <summary>Turns Vifaa's SMS settings into the SDK's, and the SDK's results into Vifaa's.</summary>
internal static class CommunicationSmsResultMapper {
    internal static SmsSendOptions? ToSmsSendOptions(CommunicationSmsSendOptions? options) =>
        options == null ? null : new SmsSendOptions(options.EnableDeliveryReport) { Tag = options.Tag };

    internal static CommunicationSmsResult ToCommunicationSmsResult(SmsSendResult result) =>
        new(result.To ?? string.Empty, result.MessageId, result.Successful, result.HttpStatusCode, result.ErrorMessage);
}

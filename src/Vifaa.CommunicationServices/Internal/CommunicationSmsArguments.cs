using System.Text.RegularExpressions;

namespace Vifaa.CommunicationServices.Internal;

/// <summary>Checks the arguments of an SMS message. Error messages never repeat them.</summary>
internal static class CommunicationSmsArguments {
    internal static void Require(string from, string message) {
        Guard.NotBlank(from, nameof(from));
        Guard.NotBlank(message, nameof(message));
    }

    internal static void RequireNumber(string number, string name) {
        Guard.NotBlank(number, name);
        if (!Regex.IsMatch(number, @"\A\+[1-9][0-9]{1,14}\z"))
            throw new ArgumentException("Use E.164 format: a plus sign, the country code and the number, digits only.", name);
    }
}

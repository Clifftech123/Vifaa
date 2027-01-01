using System.Text.RegularExpressions;

namespace Vifaa.SignalR.Internal;

/// <summary>Checks hub, user and group names. They become part of the request address.</summary>
internal static class SignalRNames {
    internal static void RequireHubName(string? hubName) {
        Guard.NotBlank(hubName!, "HubName");
        if (!Regex.IsMatch(hubName!, @"\A[A-Za-z][A-Za-z0-9_]*\z"))
            throw new ArgumentException("A hub name starts with a letter and has only letters, numbers and underscores.", "HubName");
    }

    internal static void RequireUserId(string userId, string parameterName = "userId") =>
        Guard.Identifier(userId, parameterName);

    internal static void RequireConnectionId(string connectionId, string parameterName = "connectionId") =>
        Guard.Identifier(connectionId, parameterName);

    // Null means no one is left out. Otherwise every id must be usable.
    internal static IReadOnlyList<string>? OptionalConnectionIds(IEnumerable<string>? connectionIds, string parameterName) =>
        connectionIds == null ? null : RequireAll(connectionIds, id => RequireConnectionId(id, parameterName), parameterName);

    internal static void RequireGroupName(string groupName, string parameterName = "groupName") {
        Guard.Identifier(groupName, parameterName);
        if (groupName.Length > 1024)
            throw new ArgumentException("A group name has at most 1024 characters.", parameterName);
    }

    /// <summary>Checks every name before the first request, so a bad one does not leave the others half done.</summary>
    internal static string[] RequireAll(IEnumerable<string> names, Action<string> require, string parameterName) {
        if (names == null) throw new ArgumentNullException(parameterName);
        var all = names.Distinct(StringComparer.Ordinal).ToArray();
        foreach (var name in all) require(name);
        return all;
    }
}

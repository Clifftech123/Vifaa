namespace Vifaa.WebPubSub.Internal;

/// <summary>Checks group names, user IDs and connection IDs. They become part of the request address.</summary>
internal static class WebPubSubNames {
    internal static void Group(string groupName, string parameterName) {
        // The service cannot address a name with a slash, even when the slash is encoded.
        Guard.Identifier(groupName, parameterName);
        if (groupName.Length > 1024)
            throw new ArgumentException("A group name has at most 1024 characters.", parameterName);
    }

    /// <summary>Copies the values and checks each one, so that a list is read only once.</summary>
    internal static List<string> All(IEnumerable<string> values, Action<string, string> require, string parameterName) {
        var list = values.ToList();
        foreach (var value in list)
            require(value, parameterName);
        return list;
    }
}

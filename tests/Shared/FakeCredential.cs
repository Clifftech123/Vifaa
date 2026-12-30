using System.Collections;
using System.Reflection;
using Azure.Core;
using Azure.Identity;

namespace Vifaa.Tests;

/// <summary>A credential that never reaches Microsoft Entra ID. It remembers what it was asked for.</summary>
/// <param name="token">The token to give out, or null to fail the sign-in.</param>
internal sealed class FakeCredential(string? token = null) : TokenCredential {
    private readonly List<string> _scopes = [];

    public string[] Scopes {
        get {
            lock (_scopes) return [.. _scopes];
        }
    }

    public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken) {
        lock (_scopes) _scopes.AddRange(requestContext.Scopes);
        return token == null
            ? throw new AuthenticationFailedException("no identity")
            : new AccessToken(token, DateTimeOffset.UtcNow.AddHours(1));
    }

    public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken) {
        try {
            return new(GetToken(requestContext, cancellationToken));
        }
        catch (AuthenticationFailedException error) {
            return ValueTask.FromException<AccessToken>(error);
        }
    }
}

/// <summary>Finds the credentials a client holds, however deep the Azure SDK keeps them.</summary>
internal static class HeldCredentials {
    public static List<TokenCredential> Of(object client) {
        var found = new List<TokenCredential>();
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var next = new Queue<object>([client]);
        while (next.Count > 0) {
            var item = next.Dequeue();
            // These lead to work in progress and to connections that all clients in the process share.
            if (item is string or MemberInfo or Assembly or Module or Thread or Task or Timer or CancellationTokenSource
                or HttpMessageInvoker or HttpMessageHandler || !seen.Add(item)) continue;
            Type type;
            try {
                type = item.GetType();
            }
            catch (NotSupportedException) {
                continue; // A suspended async method in .NET 11 has no type to look into.
            }
            if (type.IsPrimitive || type.IsPointer) continue;
            if (item is TokenCredential credential) found.Add(credential);
            if (item is Array array && !type.GetElementType()!.IsPrimitive && !type.GetElementType()!.IsPointer)
                foreach (var element in (IEnumerable)array)
                    if (element != null) next.Enqueue(element);
            for (var level = type; level != null; level = level.BaseType)
                foreach (var field in level.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    if (!field.FieldType.IsPointer && !field.FieldType.IsPrimitive && !field.FieldType.IsByRefLike && field.GetValue(item) is { } value)
                        next.Enqueue(value);
        }
        return found;
    }
}

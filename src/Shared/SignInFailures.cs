#nullable enable
using System;
using System.Linq;

namespace Vifaa;

/// <summary>
/// Recognises a failed sign-in, so that every package reports it as its own exception. The type is matched by
/// name, so that packages which never sign in do not have to depend on Azure.Identity.
/// </summary>
internal static class SignInFailures {
    /// <summary>The error code every package gives a failed sign-in.</summary>
    internal const string ErrorCode = "AuthenticationFailed";

    internal static bool Matches(Exception error) {
        if (error is AggregateException all) return all.InnerExceptions.Any(Matches);

        for (var type = error.GetType(); type != null; type = type.BaseType)
            if (type.FullName == "Azure.Identity.AuthenticationFailedException")
                return true;

        // Some SDKs wrap the failure in an exception of their own.
        return error.InnerException != null && Matches(error.InnerException);
    }
}

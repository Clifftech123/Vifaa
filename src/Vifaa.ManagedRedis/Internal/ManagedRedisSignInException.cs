namespace Vifaa.ManagedRedis.Internal;

/// <summary>
/// Marks a failure to get a token, whatever type the credential threw. It never leaves the package:
/// <see cref="ManagedRedisRequestExecutor"/> reports the original error.
/// </summary>
internal sealed class ManagedRedisSignInException : Exception {
    internal ManagedRedisSignInException(Exception error) : base("The sign-in failed.", error) {
    }
}

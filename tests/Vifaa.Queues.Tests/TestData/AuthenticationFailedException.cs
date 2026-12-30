// Stands in for the real exception, which lives in a package the Queues tests do not reference.
namespace Azure.Identity;

internal sealed class AuthenticationFailedException : Exception {
}

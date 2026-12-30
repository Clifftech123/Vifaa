using Microsoft.Azure.StackExchangeRedis;

namespace Vifaa.ManagedRedis.Internal;

/// <summary>Opens connections from the settings, signing in to Microsoft Entra ID first when there is no access key.</summary>
internal sealed class ManagedRedisConnector {
    // A credential that never answers must not block every later operation.
    private static readonly TimeSpan s_signInTimeout = TimeSpan.FromSeconds(30);

    private readonly ConfigurationOptions _configuration;
    private readonly TokenCredential? _credential;
    private bool _signedIn;

    internal ManagedRedisConnector(ConfigurationOptions configuration, TokenCredential? credential) {
        _configuration = configuration;
        _credential = credential;
    }

    /// <summary>Opens a connection. <see cref="ManagedRedisConnection"/> never runs two attempts at the same time.</summary>
    internal async Task<IConnectionMultiplexer> ConnectAsync() {
        if (_credential != null && !_signedIn) {
            await SignInAsync(_credential).ConfigureAwait(false);
            // The configuration now renews its own token, so a later attempt uses it as it is.
            _signedIn = true;
        }
        return await ConnectionMultiplexer.ConnectAsync(_configuration).ConfigureAwait(false);
    }

    private async Task SignInAsync(TokenCredential credential) {
        var authentication = new AzureCacheOptions { TokenCredential = credential };
        try {
            // Asked for once up front, because each failed ConfigureForAzureAsync leaves a timer running that
            // keeps asking for tokens. It also retries for a long time before it reports the failure.
            using (var timeout = new CancellationTokenSource(s_signInTimeout))
                await credential.GetTokenAsync(new TokenRequestContext(new[] { authentication.Scope }), timeout.Token).ConfigureAwait(false);
            await _configuration.ConfigureForAzureAsync(authentication).ConfigureAwait(false);
        }
        catch (Exception error) {
            throw new ManagedRedisSignInException(error);
        }
    }
}

using Akuity.Core.Authentication;
using Akuity.Core.Authentication.Basic;

namespace Akuity;

internal sealed class AuthSchemes
{
    public IAuthScheme BasicAuth { get; }

    public AuthSchemes(AkuityClientOptions options)
    {
        BasicAuth =
            BasicAuthScheme.Create(
                "BasicAuth",
                options.BasicAuthProvider,
                options.BasicAuth.WithEnvironmentDefaults("AKUITY_BASIC_AUTH_USERNAME", "AKUITY_BASIC_AUTH_PASSWORD"));
    }
}

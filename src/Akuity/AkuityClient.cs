using System.Net.Http;
using Akuity.Api;
using Akuity.Core;
using Akuity.Core.Configuration;
using Akuity.Core.Logging;
using Akuity.Core.Models;

namespace Akuity;

/// <summary>
/// The API Keys surface of the Akuity Platform REST API (grpc-gateway projection of apikey/v1). Derived mechanically from the protobuf service descriptors and google.api.http annotations published in the akuity/api-client-go Go module.
/// </summary>
public sealed class AkuityClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AkuityClient(HttpClient httpClient, AkuityClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AkuityClient/v1 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "v1"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AKUITY_LOG"),
            "AkuityClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public ApiKeyService ApiKeyService => field ??= new ApiKeyService(_rawClient, _server, _auth);

    public ArgoCdService ArgoCdService => field ??= new ArgoCdService(_rawClient, _server, _auth);

    public AuthService AuthService => field ??= new AuthService(_rawClient, _server, _auth);

    public CustomRoleService CustomRoleService => field ??= new CustomRoleService(_rawClient, _server, _auth);

    public ExtensionService ExtensionService => field ??= new ExtensionService(_rawClient, _server, _auth);

    public KargoService KargoService => field ??= new KargoService(_rawClient, _server, _auth);

    public OrganizationService OrganizationService => field ??= new OrganizationService(_rawClient, _server, _auth);

    public SystemService SystemService => field ??= new SystemService(_rawClient, _server, _auth);
}

namespace Akuity.Requests.AuthService;

/// <summary>
/// The inputs of the AuthServiceGetOidcProviderDetails operation.
/// </summary>
public sealed record AuthServiceGetOidcProviderDetailsRequest
{
    public string? DiscoveryUrl { get; init; }
}

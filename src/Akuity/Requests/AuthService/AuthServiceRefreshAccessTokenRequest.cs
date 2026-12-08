using System.Collections.Generic;
using System.Text.Json;

namespace Akuity.Requests.AuthService;

/// <summary>
/// The inputs of the AuthServiceRefreshAccessToken operation.
/// </summary>
public sealed record AuthServiceRefreshAccessTokenRequest
{
    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.ApiKeyService;

/// <summary>
/// The inputs of the ApiKeyServiceRegenerateApiKeySecret operation.
/// </summary>
public sealed record ApiKeyServiceRegenerateApiKeySecretRequest
{
    public required string Id { get; init; }

    public required AkuityApikeyV1RegenerateApiKeySecretRequest Body { get; init; }
}

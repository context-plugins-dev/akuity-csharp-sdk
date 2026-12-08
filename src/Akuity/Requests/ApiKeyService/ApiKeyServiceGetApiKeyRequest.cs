namespace Akuity.Requests.ApiKeyService;

/// <summary>
/// The inputs of the ApiKeyServiceGetApiKey operation.
/// </summary>
public sealed record ApiKeyServiceGetApiKeyRequest
{
    public required string Id { get; init; }
}

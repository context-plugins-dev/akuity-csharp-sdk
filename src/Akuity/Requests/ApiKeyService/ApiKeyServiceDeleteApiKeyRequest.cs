namespace Akuity.Requests.ApiKeyService;

/// <summary>
/// The inputs of the ApiKeyServiceDeleteApiKey operation.
/// </summary>
public sealed record ApiKeyServiceDeleteApiKeyRequest
{
    public required string Id { get; init; }
}

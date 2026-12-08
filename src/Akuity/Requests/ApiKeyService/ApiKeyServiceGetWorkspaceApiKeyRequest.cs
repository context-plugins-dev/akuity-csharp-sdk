namespace Akuity.Requests.ApiKeyService;

/// <summary>
/// The inputs of the ApiKeyServiceGetWorkspaceApiKey operation.
/// </summary>
public sealed record ApiKeyServiceGetWorkspaceApiKeyRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}

namespace Akuity.Requests.ApiKeyService;

/// <summary>
/// The inputs of the ApiKeyServiceDeleteWorkspaceApiKey operation.
/// </summary>
public sealed record ApiKeyServiceDeleteWorkspaceApiKeyRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}

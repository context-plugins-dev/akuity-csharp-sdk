using Akuity.Models;

namespace Akuity.Requests.ApiKeyService;

/// <summary>
/// The inputs of the ApiKeyServiceRegenerateWorkspaceApiKeySecret operation.
/// </summary>
public sealed record ApiKeyServiceRegenerateWorkspaceApiKeySecretRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityApikeyV1RegenerateWorkspaceApiKeySecretRequest Body { get; init; }
}

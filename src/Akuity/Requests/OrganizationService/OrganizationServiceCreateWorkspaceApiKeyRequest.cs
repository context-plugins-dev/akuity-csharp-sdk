using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateWorkspaceApiKey operation.
/// </summary>
public sealed record OrganizationServiceCreateWorkspaceApiKeyRequest
{
    public required string Id { get; init; }

    public required string WorkspaceId { get; init; }

    public required AkuityOrganizationV1CreateWorkspaceApiKeyRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateWorkspaceCustomRole operation.
/// </summary>
public sealed record OrganizationServiceCreateWorkspaceCustomRoleRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required AkuityOrganizationV1CreateWorkspaceCustomRoleRequest Body { get; init; }
}

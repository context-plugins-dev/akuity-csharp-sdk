using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateWorkspaceCustomRole operation.
/// </summary>
public sealed record OrganizationServiceUpdateWorkspaceCustomRoleRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateWorkspaceCustomRoleRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateWorkspaceMembers operation.
/// </summary>
public sealed record OrganizationServiceUpdateWorkspaceMembersRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required AkuityOrganizationV1UpdateWorkspaceMembersRequest Body { get; init; }
}

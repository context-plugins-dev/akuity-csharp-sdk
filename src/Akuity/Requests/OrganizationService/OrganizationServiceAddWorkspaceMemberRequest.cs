using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceAddWorkspaceMember operation.
/// </summary>
public sealed record OrganizationServiceAddWorkspaceMemberRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required AkuityOrganizationV1AddWorkspaceMemberRequest Body { get; init; }
}

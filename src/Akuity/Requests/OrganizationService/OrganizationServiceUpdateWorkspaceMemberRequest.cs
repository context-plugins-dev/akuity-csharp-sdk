using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateWorkspaceMember operation.
/// </summary>
public sealed record OrganizationServiceUpdateWorkspaceMemberRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateWorkspaceMemberRequest Body { get; init; }
}

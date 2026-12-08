using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceAddTeamMember operation.
/// </summary>
public sealed record OrganizationServiceAddTeamMemberRequest
{
    public required string OrganizationId { get; init; }

    public required string TeamName { get; init; }

    public required AkuityOrganizationV1AddTeamMemberRequest Body { get; init; }
}

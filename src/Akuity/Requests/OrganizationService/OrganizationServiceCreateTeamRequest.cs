using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateTeam operation.
/// </summary>
public sealed record OrganizationServiceCreateTeamRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1CreateTeamRequest Body { get; init; }
}

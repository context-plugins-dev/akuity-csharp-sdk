using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateTeam operation.
/// </summary>
public sealed record OrganizationServiceUpdateTeamRequest
{
    public required string OrganizationId { get; init; }

    public required string Name { get; init; }

    public required AkuityOrganizationV1UpdateTeamRequest Body { get; init; }
}

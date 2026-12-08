namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteTeam operation.
/// </summary>
public sealed record OrganizationServiceDeleteTeamRequest
{
    public required string OrganizationId { get; init; }

    public required string Name { get; init; }
}

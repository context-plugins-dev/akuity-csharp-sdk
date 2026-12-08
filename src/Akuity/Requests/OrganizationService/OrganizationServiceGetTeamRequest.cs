namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetTeam operation.
/// </summary>
public sealed record OrganizationServiceGetTeamRequest
{
    public required string OrganizationId { get; init; }

    public required string Name { get; init; }
}

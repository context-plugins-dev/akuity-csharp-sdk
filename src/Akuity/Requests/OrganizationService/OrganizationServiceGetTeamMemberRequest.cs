namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetTeamMember operation.
/// </summary>
public sealed record OrganizationServiceGetTeamMemberRequest
{
    public required string OrganizationId { get; init; }

    public required string TeamName { get; init; }

    public required string Id { get; init; }
}

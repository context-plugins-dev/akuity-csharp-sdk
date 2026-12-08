namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceRemoveTeamMember operation.
/// </summary>
public sealed record OrganizationServiceRemoveTeamMemberRequest
{
    public required string OrganizationId { get; init; }

    public required string TeamName { get; init; }

    public required string Id { get; init; }
}

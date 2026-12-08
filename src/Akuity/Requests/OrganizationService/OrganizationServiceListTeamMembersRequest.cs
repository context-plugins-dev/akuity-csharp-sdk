namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListTeamMembers operation.
/// </summary>
public sealed record OrganizationServiceListTeamMembersRequest
{
    public required string OrganizationId { get; init; }

    public required string TeamName { get; init; }

    public string? Limit { get; init; }

    public string? Offset { get; init; }
}

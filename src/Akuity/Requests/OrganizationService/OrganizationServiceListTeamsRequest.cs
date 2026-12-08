namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListTeams operation.
/// </summary>
public sealed record OrganizationServiceListTeamsRequest
{
    public required string OrganizationId { get; init; }

    public string? Limit { get; init; }

    public string? Offset { get; init; }
}

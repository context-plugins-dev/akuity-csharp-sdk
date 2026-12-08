namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetTeamOidcMap operation.
/// </summary>
public sealed record OrganizationServiceGetTeamOidcMapRequest
{
    public required string OrganizationId { get; init; }
}

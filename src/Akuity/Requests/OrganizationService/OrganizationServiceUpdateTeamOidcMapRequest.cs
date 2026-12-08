using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateTeamOidcMap operation.
/// </summary>
public sealed record OrganizationServiceUpdateTeamOidcMapRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1UpdateTeamOidcMapRequest Body { get; init; }
}

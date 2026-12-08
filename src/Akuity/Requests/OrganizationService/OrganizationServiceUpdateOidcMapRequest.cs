using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateOidcMap operation.
/// </summary>
public sealed record OrganizationServiceUpdateOidcMapRequest
{
    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateOidcMapRequest Body { get; init; }
}

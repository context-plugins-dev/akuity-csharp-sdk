using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceResolveIncidents operation.
/// </summary>
public sealed record OrganizationServiceResolveIncidentsRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1ResolveIncidentsRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceResolveIncidents1 operation.
/// </summary>
public sealed record OrganizationServiceResolveIncidents1Request
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1ResolveIncidentsRequest Body { get; init; }
}

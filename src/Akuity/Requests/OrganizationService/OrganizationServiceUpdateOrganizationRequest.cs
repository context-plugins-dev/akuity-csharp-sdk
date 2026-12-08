using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateOrganization operation.
/// </summary>
public sealed record OrganizationServiceUpdateOrganizationRequest
{
    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateOrganizationRequest Body { get; init; }
}

using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateOrganization operation.
/// </summary>
public sealed record OrganizationServiceCreateOrganizationRequest
{
    public required AkuityOrganizationV1CreateOrganizationRequest Body { get; init; }
}

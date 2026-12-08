using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceVerifyOrganizationDomains operation.
/// </summary>
public sealed record OrganizationServiceVerifyOrganizationDomainsRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1VerifyOrganizationDomainsRequest Body { get; init; }
}

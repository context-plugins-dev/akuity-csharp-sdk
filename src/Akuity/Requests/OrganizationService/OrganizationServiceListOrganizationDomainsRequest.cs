namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListOrganizationDomains operation.
/// </summary>
public sealed record OrganizationServiceListOrganizationDomainsRequest
{
    public required string OrganizationId { get; init; }
}

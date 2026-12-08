namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteOrganizationDomain operation.
/// </summary>
public sealed record OrganizationServiceDeleteOrganizationDomainRequest
{
    public required string OrganizationId { get; init; }

    public required string Domain { get; init; }
}

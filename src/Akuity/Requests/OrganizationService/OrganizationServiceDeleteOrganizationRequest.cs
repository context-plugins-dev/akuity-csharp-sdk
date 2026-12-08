namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteOrganization operation.
/// </summary>
public sealed record OrganizationServiceDeleteOrganizationRequest
{
    public required string Id { get; init; }
}

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceJoinOrganization operation.
/// </summary>
public sealed record OrganizationServiceJoinOrganizationRequest
{
    public required string Id { get; init; }
}

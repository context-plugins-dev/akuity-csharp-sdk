namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListOrganizationMembers operation.
/// </summary>
public sealed record OrganizationServiceListOrganizationMembersRequest
{
    public required string Id { get; init; }
}

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetUserRoleInOrganization operation.
/// </summary>
public sealed record OrganizationServiceGetUserRoleInOrganizationRequest
{
    public required string Id { get; init; }
}

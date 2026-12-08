namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetOrganizationPermissions operation.
/// </summary>
public sealed record OrganizationServiceGetOrganizationPermissionsRequest
{
    public required string Id { get; init; }
}

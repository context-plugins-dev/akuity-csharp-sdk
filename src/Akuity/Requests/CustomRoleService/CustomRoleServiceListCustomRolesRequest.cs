namespace Akuity.Requests.CustomRoleService;

/// <summary>
/// The inputs of the CustomRoleServiceListCustomRoles operation.
/// </summary>
public sealed record CustomRoleServiceListCustomRolesRequest
{
    public string? OrganizationId { get; init; }
}

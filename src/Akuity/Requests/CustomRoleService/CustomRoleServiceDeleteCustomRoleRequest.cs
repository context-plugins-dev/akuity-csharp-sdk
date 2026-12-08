namespace Akuity.Requests.CustomRoleService;

/// <summary>
/// The inputs of the CustomRoleServiceDeleteCustomRole operation.
/// </summary>
public sealed record CustomRoleServiceDeleteCustomRoleRequest
{
    public required string Id { get; init; }
}

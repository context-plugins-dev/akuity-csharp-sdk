namespace Akuity.Requests.CustomRoleService;

/// <summary>
/// The inputs of the CustomRoleServiceGetCustomRole operation.
/// </summary>
public sealed record CustomRoleServiceGetCustomRoleRequest
{
    public required string Id { get; init; }
}

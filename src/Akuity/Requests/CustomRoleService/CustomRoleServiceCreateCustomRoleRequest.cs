using Akuity.Models;

namespace Akuity.Requests.CustomRoleService;

/// <summary>
/// The inputs of the CustomRoleServiceCreateCustomRole operation.
/// </summary>
public sealed record CustomRoleServiceCreateCustomRoleRequest
{
    public required AkuityCustomroleV1CreateCustomRoleRequest Body { get; init; }
}

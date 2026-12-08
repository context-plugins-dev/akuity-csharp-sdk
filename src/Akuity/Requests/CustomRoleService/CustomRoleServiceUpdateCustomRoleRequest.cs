using Akuity.Models;

namespace Akuity.Requests.CustomRoleService;

/// <summary>
/// The inputs of the CustomRoleServiceUpdateCustomRole operation.
/// </summary>
public sealed record CustomRoleServiceUpdateCustomRoleRequest
{
    public required string Id { get; init; }

    public required AkuityCustomroleV1UpdateCustomRoleRequest Body { get; init; }
}

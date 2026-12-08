using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateCustomRole operation.
/// </summary>
public sealed record OrganizationServiceUpdateCustomRoleRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityOrganizationV1UpdateCustomRoleRequest Body { get; init; }
}

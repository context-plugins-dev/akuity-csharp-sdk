using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceCreateCustomRole operation.
/// </summary>
public sealed record OrganizationServiceCreateCustomRoleRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1CreateCustomRoleRequest Body { get; init; }
}

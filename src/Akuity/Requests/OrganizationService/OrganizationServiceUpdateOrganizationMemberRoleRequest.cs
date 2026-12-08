using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateOrganizationMemberRole operation.
/// </summary>
public sealed record OrganizationServiceUpdateOrganizationMemberRoleRequest
{
    public required string Id { get; init; }

    public required string MemberId { get; init; }

    public required AkuityOrganizationV1UpdateOrganizationMemberRoleRequest Body { get; init; }
}

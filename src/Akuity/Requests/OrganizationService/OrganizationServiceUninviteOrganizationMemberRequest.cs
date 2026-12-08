using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUninviteOrganizationMember operation.
/// </summary>
public sealed record OrganizationServiceUninviteOrganizationMemberRequest
{
    public required string Id { get; init; }

    public required AkuityOrganizationV1UninviteOrganizationMemberRequest Body { get; init; }
}

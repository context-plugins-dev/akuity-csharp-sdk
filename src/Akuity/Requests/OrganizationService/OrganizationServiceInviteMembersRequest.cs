using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceInviteMembers operation.
/// </summary>
public sealed record OrganizationServiceInviteMembersRequest
{
    public required string Id { get; init; }

    public required AkuityOrganizationV1InviteMembersRequest Body { get; init; }
}

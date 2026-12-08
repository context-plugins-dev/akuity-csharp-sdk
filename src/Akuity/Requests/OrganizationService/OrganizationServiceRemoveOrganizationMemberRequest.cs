namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceRemoveOrganizationMember operation.
/// </summary>
public sealed record OrganizationServiceRemoveOrganizationMemberRequest
{
    public required string Id { get; init; }

    public required string MemberId { get; init; }
}

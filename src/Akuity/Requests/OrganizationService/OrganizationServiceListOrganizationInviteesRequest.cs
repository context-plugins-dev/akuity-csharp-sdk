namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListOrganizationInvitees operation.
/// </summary>
public sealed record OrganizationServiceListOrganizationInviteesRequest
{
    public required string Id { get; init; }
}

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteCustomRole operation.
/// </summary>
public sealed record OrganizationServiceDeleteCustomRoleRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }
}

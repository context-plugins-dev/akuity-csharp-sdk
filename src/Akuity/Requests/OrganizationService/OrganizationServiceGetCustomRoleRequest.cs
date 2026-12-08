namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetCustomRole operation.
/// </summary>
public sealed record OrganizationServiceGetCustomRoleRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }
}

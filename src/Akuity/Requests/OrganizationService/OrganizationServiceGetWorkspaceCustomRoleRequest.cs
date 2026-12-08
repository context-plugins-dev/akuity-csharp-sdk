namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetWorkspaceCustomRole operation.
/// </summary>
public sealed record OrganizationServiceGetWorkspaceCustomRoleRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}

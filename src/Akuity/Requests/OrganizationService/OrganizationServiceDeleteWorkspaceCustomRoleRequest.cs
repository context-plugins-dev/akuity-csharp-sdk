namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteWorkspaceCustomRole operation.
/// </summary>
public sealed record OrganizationServiceDeleteWorkspaceCustomRoleRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}

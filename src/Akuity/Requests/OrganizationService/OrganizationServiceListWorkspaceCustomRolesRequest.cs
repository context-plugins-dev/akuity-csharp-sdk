namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListWorkspaceCustomRoles operation.
/// </summary>
public sealed record OrganizationServiceListWorkspaceCustomRolesRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }
}

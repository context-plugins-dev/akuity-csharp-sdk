namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListWorkspaceMembers operation.
/// </summary>
public sealed record OrganizationServiceListWorkspaceMembersRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }
}

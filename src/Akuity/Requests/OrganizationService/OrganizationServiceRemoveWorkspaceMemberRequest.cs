namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceRemoveWorkspaceMember operation.
/// </summary>
public sealed record OrganizationServiceRemoveWorkspaceMemberRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}

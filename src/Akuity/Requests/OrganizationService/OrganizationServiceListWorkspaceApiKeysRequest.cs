namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListWorkspaceApiKeys operation.
/// </summary>
public sealed record OrganizationServiceListWorkspaceApiKeysRequest
{
    public required string Id { get; init; }

    public required string WorkspaceId { get; init; }
}

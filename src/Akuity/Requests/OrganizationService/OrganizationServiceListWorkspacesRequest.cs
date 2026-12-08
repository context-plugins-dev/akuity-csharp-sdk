namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListWorkspaces operation.
/// </summary>
public sealed record OrganizationServiceListWorkspacesRequest
{
    public required string OrganizationId { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }
}

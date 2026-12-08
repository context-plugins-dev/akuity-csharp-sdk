namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListInstanceRepos operation.
/// </summary>
public sealed record ArgoCdServiceListInstanceReposRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }
}

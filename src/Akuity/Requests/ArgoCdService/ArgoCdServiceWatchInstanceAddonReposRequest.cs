namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceWatchInstanceAddonRepos operation.
/// </summary>
public sealed record ArgoCdServiceWatchInstanceAddonReposRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public string? AddonRepoId { get; init; }
}
